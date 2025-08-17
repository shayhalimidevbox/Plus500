using AutoMapper;
using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Configuration;
using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.BonusServices.BonusService.Model.Configuration;
using IVS.BonusServices.BonusService.Repositories;
using IVS.BonusServices.BonusService.Services;
using IVS.Enums;
using IVS.FuturesTradingServices.FuturesTradingService.Client;
using IVS.FuturesTradingServices.FuturesTradingService.Client.Api.BackOffice.Commissions;
using IVS.FuturesTradingServices.FuturesTradingService.Client.Api.Trade.Commissions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace IVS.BonusService.Tests.Services
{
    [TestClass]
    public class BonusAllocationServiceTests
    {
        private Mock<IEventsPublisher> _eventsPublisherMock = null!;
        private BonusAllocationService _bonusAllocationService = null!;
        private Mock<IBonusAllocationRepository> _bonusAllocationRepositoryMock = null!;
        private readonly Mapper _mapper;
        private Mock<INotificationProcessor> _notificationProcessorMock = null!;
        private Mock<IOngoingBonusAllocationProcessor> _ongoingBonusAllocationProcessorMock = null!;
        private Mock<ICashBonusAllocationProcessor> _cashBonusAllocationProcessorMock = null!;
        private Mock<IInitialDepositBonusAllocationProcessor> _initialDepositBonusAllocationProcessorMock = null!;
        private Mock<IFuturesTradingServiceClient> _futuresTradingServiceClientMock = null!;
        private Mock<IBonusConfigurationService> _bonusConfigurationService = null!;


        public BonusAllocationServiceTests()
        {
            _mapper = new Mapper(new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>()));
        }

        [TestInitialize]
        public void Initialize()
        {
            _ongoingBonusAllocationProcessorMock = new Mock<IOngoingBonusAllocationProcessor>();
            _cashBonusAllocationProcessorMock = new Mock<ICashBonusAllocationProcessor>();
            _initialDepositBonusAllocationProcessorMock = new Mock<IInitialDepositBonusAllocationProcessor>();
            _bonusAllocationRepositoryMock = new Mock<IBonusAllocationRepository>();
            _bonusAllocationRepositoryMock.Setup(mock =>
                    mock.GetFilteredAsync(It.IsAny<GetBonusAllocationsFilteredRequest>(),
                        It.IsAny<CancellationToken>()))
                .ReturnsAsync(new GetBonusAllocationsFilteredResult
                {
                    IsSuccess = true,
                    TotalRecords = 1,
                    Records = new List<BonusAllocationBundle>()
                });
            _eventsPublisherMock = new Mock<IEventsPublisher>();
            _notificationProcessorMock = new Mock<INotificationProcessor>();
            _futuresTradingServiceClientMock = new Mock<IFuturesTradingServiceClient>();
            _bonusConfigurationService = new Mock<IBonusConfigurationService>();

            _bonusAllocationService = new BonusAllocationService(
                _bonusAllocationRepositoryMock.Object,
                _mapper,
                NullLogger<BonusAllocationService>.Instance,
                _eventsPublisherMock.Object,
                _notificationProcessorMock.Object,
                _ongoingBonusAllocationProcessorMock.Object,
                _cashBonusAllocationProcessorMock.Object,
                _initialDepositBonusAllocationProcessorMock.Object,
                _futuresTradingServiceClientMock.Object,
                _bonusConfigurationService.Object);
        }

        [TestMethod]
        public async Task GetAllocationsLogReportByFilterAsync_HappyPath()
        {
            //arrange
            var getAllocationsLogReportByFilterResult = new GetAllocationsLogReportByFilterResult
            {
                IsSuccess = true,
                TotalRecords = 2,
                Records =
                [
                    new AllocationsLogRecord()
                    {
                        BonusAllocationLogId = 1,
                        TriggerId = 11,
                    },
                    new AllocationsLogRecord()
                    {
                        BonusAllocationLogId = 2,
                    }
                ]
            };
            var GetCommissionsByIdsResultApi = new GetCommissionsByIdsResultApi
            {
                IsSuccess = true,
                Commissions =
                [
                    new CommissionApi
                    {
                        CommissionId = 11,
                        TradeId = 111
                    }
                ]
            };
            _bonusAllocationRepositoryMock
                .Setup(mock => mock.GetAllocationsLogReportByFilterAsync(
                    It.IsAny<GetAllocationsLogReportByFilterRequest>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(getAllocationsLogReportByFilterResult);
            _futuresTradingServiceClientMock
                .Setup(mock => mock.BackOffice.GetCommissionsByIdsAsync(
                    It.IsAny<GetCommissionsByIdsRequestApi>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetCommissionsByIdsResultApi);

            var getAllocationsLogReportByFilterRequest = new GetAllocationsLogReportByFilterRequest
            {
                IsDescending = true,
                OrderBy = EGetBonusAllocationsLogReportByFiltersOrderBy.BonusAllocationsLogId,
                StartIndex = 0,
                MaximumRecords = 50,
                BonusAllocationId = 200
            };

            //act
            var result = await _bonusAllocationService.GetAllocationsLogReportByFilterAsync(
                getAllocationsLogReportByFilterRequest,
                
                CancellationToken.None);

            //assert
            var record1 = result.Records?.First(record => record.BonusAllocationLogId == 1);
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(result.TotalRecords, 2);
            Assert.AreEqual(record1?.TradeId, 111);
            _bonusAllocationRepositoryMock.Verify(mock => mock.GetAllocationsLogReportByFilterAsync(
                    It.Is<GetAllocationsLogReportByFilterRequest>(request =>
                        request.IsDescending == true &&
                        request.OrderBy == EGetBonusAllocationsLogReportByFiltersOrderBy.BonusAllocationsLogId &&
                        request.StartIndex == 0 &&
                        request.MaximumRecords == 50 &&
                        request.BonusAllocationId == 200),
                    It.IsAny<CancellationToken>()),
                Times.Once());
            _futuresTradingServiceClientMock.Verify(mock => mock.BackOffice.GetCommissionsByIdsAsync(
                    It.Is<GetCommissionsByIdsRequestApi>(request =>
                        request.CommissionsIds.Contains(11) &&
                        request.CommissionsIds.Count == 1),
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [TestMethod]
        public async Task GetAllocationsLogReportByFilterAsync_BonusAllocationRepositoryFails()
        {
            //arrange
            var GetCommissionsByIdsResultApi = new GetCommissionsByIdsResultApi
            {
                IsSuccess = true,
                Commissions =
                [
                    new CommissionApi
                    {
                        CommissionId = 11,
                        TradeId = 111
                    }
                ]
            };
            var errorMessage = "BonusAllocationRepositoryMock.GetAllocationsLogReportByFilterAsync Failed";
            _bonusAllocationRepositoryMock
                .Setup(mock => mock.GetAllocationsLogReportByFilterAsync(
                    It.IsAny<GetAllocationsLogReportByFilterRequest>(),
                    It.IsAny<CancellationToken>()))
                .Throws(new Exception(errorMessage));
            _futuresTradingServiceClientMock
                .Setup(mock => mock.BackOffice.GetCommissionsByIdsAsync(
                    It.IsAny<GetCommissionsByIdsRequestApi>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(GetCommissionsByIdsResultApi);

            var getAllocationsLogReportByFilterRequest = new GetAllocationsLogReportByFilterRequest
            {
                IsDescending = true,
                OrderBy = EGetBonusAllocationsLogReportByFiltersOrderBy.BonusAllocationsLogId,
                StartIndex = 0,
                MaximumRecords = 50,
                BonusAllocationId = 200
            };

            //act
            var result = await _bonusAllocationService.GetAllocationsLogReportByFilterAsync(
                getAllocationsLogReportByFilterRequest,
                CancellationToken.None);

            //assert
            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual(result.ErrorMessage, errorMessage);
            _bonusAllocationRepositoryMock.Verify(mock => mock.GetAllocationsLogReportByFilterAsync(
                    It.Is<GetAllocationsLogReportByFilterRequest>(request =>
                        request.IsDescending == true &&
                        request.OrderBy == EGetBonusAllocationsLogReportByFiltersOrderBy.BonusAllocationsLogId &&
                        request.StartIndex == 0 &&
                        request.MaximumRecords == 50 &&
                        request.BonusAllocationId == 200),
                    It.IsAny<CancellationToken>()),
                Times.Once());
            _futuresTradingServiceClientMock.Verify(mock => mock.BackOffice.GetCommissionsByIdsAsync(
                    It.Is<GetCommissionsByIdsRequestApi>(request =>
                        request.CommissionsIds.Contains(11) &&
                        request.CommissionsIds.Count == 1),
                    It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [TestMethod]
        public async Task GetAllocationsLogReportByFilterAsync_FuturesTradingServiceClientFails()
        {
            //arrange
            var getAllocationsLogReportByFilterResult = new GetAllocationsLogReportByFilterResult
            {
                IsSuccess = true,
                TotalRecords = 2,
                Records =
                [
                    new AllocationsLogRecord()
                    {
                        BonusAllocationLogId = 1,
                        TriggerId = 11,
                    },
                    new AllocationsLogRecord()
                    {
                        BonusAllocationLogId = 2,
                    }
                ]
            };
            var errorMessage = "FuturesTradingServiceClientMock.GetCommissionsByIdsAsync Failed";
            _bonusAllocationRepositoryMock
                .Setup(mock => mock.GetAllocationsLogReportByFilterAsync(
                    It.IsAny<GetAllocationsLogReportByFilterRequest>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(getAllocationsLogReportByFilterResult);
            _futuresTradingServiceClientMock
                .Setup(mock => mock.BackOffice.GetCommissionsByIdsAsync(
                    It.IsAny<GetCommissionsByIdsRequestApi>(),
                    It.IsAny<CancellationToken>()))
                .Throws(new Exception(errorMessage));

            var getAllocationsLogReportByFilterRequest = new GetAllocationsLogReportByFilterRequest
            {
                IsDescending = true,
                OrderBy = EGetBonusAllocationsLogReportByFiltersOrderBy.BonusAllocationsLogId,
                StartIndex = 0,
                MaximumRecords = 50,
                BonusAllocationId = 200
            };

            //act
            var result = await _bonusAllocationService.GetAllocationsLogReportByFilterAsync(
                getAllocationsLogReportByFilterRequest,
                CancellationToken.None);

            //assert
            Assert.IsFalse(result.IsSuccess);
            Assert.AreEqual(result.ErrorMessage, errorMessage);
            _bonusAllocationRepositoryMock.Verify(mock => mock.GetAllocationsLogReportByFilterAsync(
                    It.Is<GetAllocationsLogReportByFilterRequest>(request =>
                        request.IsDescending == true &&
                        request.OrderBy == EGetBonusAllocationsLogReportByFiltersOrderBy.BonusAllocationsLogId &&
                        request.StartIndex == 0 &&
                        request.MaximumRecords == 50 &&
                        request.BonusAllocationId == 200),
                    It.IsAny<CancellationToken>()),
                Times.Once());
            _futuresTradingServiceClientMock.Verify(mock => mock.BackOffice.GetCommissionsByIdsAsync(
                    It.Is<GetCommissionsByIdsRequestApi>(request =>
                        request.CommissionsIds.Contains(11) &&
                        request.CommissionsIds.Count == 1),
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [TestMethod]
        public async Task HandleDepositEventAsync_CanAllocateBonus()
        {
            //arrange
            var configuration = new BonusConfiguration
            {
                Name = "n",
                BonusConfigurationId = 1,
                Revision = 2,
                BonusAmountInUsd = 1,
                EventType = EBonusEventType.InitialDeposit,
                IsEnabled = true,
                MinDepositAmountInUsd = 1,
                TimeToLiveDays = 10,
                BonusType = EBonusType.CommissionCredit
            };
            var expectedAllocation = new BonusAllocation
            {
                BonusConfigurationId = configuration.BonusConfigurationId,
                Revision = configuration.Revision,
                LastUpdateDate = new DateTime(1999, 9, 9, 9, 9, 9, DateTimeKind.Utc),
                UserRoleId = 12,
                RemainingAmountInUserCurrency = 1,
                CreationDate = new DateTime(1999, 9, 9, 9, 9, 10, DateTimeKind.Utc),
                BonusAllocationId = 2,
                Status = EBonusAllocationStatus.Allocated,
                BonusAmountInUserCurrency = 1
            };
            _bonusAllocationRepositoryMock
                .Setup(x => x.InsertAsync(It.IsAny<BonusAllocation>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedAllocation.BonusAllocationId);

            var createDepositBasedAllocationRequest = new CreateDepositBasedAllocationRequest
            {
                UserRoleId = 12,
                ProductType = EProductType.Futures,
                DepositAmountInUserCurrency = 100,
                PreFirstDeposit = true,
                RegulationType = ERegulationType.CFTC
            };
            _initialDepositBonusAllocationProcessorMock
                .Setup(x => x.TryAllocateInitialDepositBonusAsync(It.IsAny<CreateDepositBasedAllocationRequest>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CreateBonusAllocationResult
                {
                    IsSuccess = true,
                    SelectedBonusConfiguration = configuration,
                    EligibleBonusType = new List<EBonusType> { EBonusType.CommissionCredit }
                });

            //act
            var result =
                await _bonusAllocationService.TryAllocateAsync(createDepositBasedAllocationRequest,
                    CancellationToken.None);

            //assert
            Assert.IsTrue(result.IsSuccess);
            var expireDate = DateTime.UtcNow + TimeSpan.FromDays(configuration.TimeToLiveDays.Value);
            _bonusAllocationRepositoryMock.Verify(
                mock => mock.InsertAsync(
                    It.Is<BonusAllocation>(ba =>
                        ba.BonusAmountInUserCurrency == expectedAllocation.BonusAmountInUserCurrency &&
                        ba.ExpiryDate < expireDate + TimeSpan.FromSeconds(10) &&
                        ba.UserRoleId == expectedAllocation.UserRoleId &&
                        ba.BonusConfigurationId == configuration.BonusConfigurationId &&
                        ba.Revision == configuration.Revision &&
                        ba.ExpiryDate > expireDate - TimeSpan.FromSeconds(10)
                    ),
                    It.IsAny<CancellationToken>()), Times.Once);

            _eventsPublisherMock.Verify(mock => mock.PublishAllocationSummaryAsync(expectedAllocation.UserRoleId,
                It.Is<BonusTypeSummary>(summary =>
                    summary.ActiveBonusAmount == expectedAllocation.RemainingAmountInUserCurrency &&
                    summary.BonusType == configuration.BonusType), It.IsAny<CancellationToken>()), Times.Once());
            _notificationProcessorMock.Verify(
                mock => mock.SendBonusAllocationNotificationAsync(It.IsAny<BonusAllocation>(),
                    It.IsAny<EBonusType>(), It.IsAny<EBonusEventType>(), It.IsAny<CancellationToken>()), Times.Once);
            _eventsPublisherMock.Verify(
                mock => mock.PublishBonusAllocationChange(
                    It.Is<BonusAllocation>(ba => ba.BonusAllocationId == expectedAllocation.BonusAllocationId),
                    EBonusType.CommissionCredit, EProductType.Futures, It.IsAny<CancellationToken>()), Times.Once());
        }

        [TestMethod]
        public async Task HandleDepositEventAsync_CantAllocateBonus()
        {
            //arrange
            var createDepositBasedAllocationRequest = new CreateDepositBasedAllocationRequest
            {
                UserRoleId = 1,
                ProductType = EProductType.Futures,
                DepositAmountInUserCurrency = 100,
                PreFirstDeposit = true,
                RegulationType = ERegulationType.CFTC
            };
            _initialDepositBonusAllocationProcessorMock
                .Setup(x => x.TryAllocateInitialDepositBonusAsync(It.IsAny<CreateDepositBasedAllocationRequest>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CreateBonusAllocationResult
                {
                    IsSuccess = false
                });

            //act
            await _bonusAllocationService.TryAllocateAsync(createDepositBasedAllocationRequest, CancellationToken.None);

            //assert
            _bonusAllocationRepositoryMock.Verify(
                mock => mock.InsertAsync(It.IsAny<BonusAllocation>(), It.IsAny<CancellationToken>()), Times.Never);
            _eventsPublisherMock.Verify(
                mock => mock.PublishAllocationSummaryAsync(It.IsAny<long>(), It.IsAny<BonusTypeSummary>(),
                    It.IsAny<CancellationToken>()), Times.Never);
        }

        [TestMethod]
        public async Task GetBonusAllocationsSnapshotAsync_HappyPath()
        {
            //arrange
            var snapshotDate = new DateTime(2024, 12, 1);
            var request = new GetBonusAllocationSnapshotRequest
            {
                SnapshotDate = snapshotDate
            };

            var filteredAllocations = new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                Records = new List<BonusAllocationBundle>
                {
                    new BonusAllocationBundle
                    {
                        BonusAllocation = new BonusAllocation
                        {
                            BonusAllocationId = 1,
                            Status = EBonusAllocationStatus.Allocated,
                            CreationDate = snapshotDate.AddDays(-1)
                        }
                    },
                    new BonusAllocationBundle
                    {
                        BonusAllocation = new BonusAllocation
                        {
                            BonusAllocationId = 2,
                            Status = EBonusAllocationStatus.Fulfilled,
                            LastUpdateDate = snapshotDate.AddDays(1)
                        }
                    }
                }
            };

            var snapshotData = new Dictionary<long, BonusAllocationAmountSnapshot>
            {
                {
                    1, new BonusAllocationAmountSnapshot
                    {
                        RemainingAmountInUserCurrency = 100,
                        Status = EBonusAllocationStatus.Allocated,
                        LastModificationDate = snapshotDate.AddDays(-1)
                    }
                },
                {
                    2, new BonusAllocationAmountSnapshot
                    {
                        RemainingAmountInUserCurrency = 200,
                        Status = EBonusAllocationStatus.PartiallyUsed,
                        LastModificationDate = snapshotDate.AddDays(-2)
                    }
                }
            };

            _bonusAllocationRepositoryMock
                .Setup(mock => mock.GetSnapshotRecordsAsync(It.IsAny<GetBonusAllocationSnapshotRequest>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(filteredAllocations);

            _bonusAllocationRepositoryMock
                .Setup(mock =>
                    mock.GetAllocationsAmountsSnapshotAsync(It.IsAny<GetBonusAllocationsAmountsSnapshotRequest>(),
                        It.IsAny<CancellationToken>()))
                .ReturnsAsync(snapshotData);

            //act
            var result = await _bonusAllocationService.GetBonusSnapshotAsync(request, CancellationToken.None);

            //assert
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(2, result.Records?.Count);

            var record1 = result.Records?.FirstOrDefault(record => record.BonusAllocation.BonusAllocationId == 1);
            Assert.AreEqual(100, record1?.BonusAllocation.RemainingAmountInUserCurrency);
            Assert.AreEqual(EBonusAllocationStatus.Allocated, record1?.BonusAllocation.Status);
            Assert.AreEqual(snapshotDate.AddDays(-1), record1?.BonusAllocation.LastUpdateDate);

            var record2 = result.Records?.FirstOrDefault(record => record.BonusAllocation.BonusAllocationId == 2);
            Assert.AreEqual(200, record2?.BonusAllocation.RemainingAmountInUserCurrency);
            Assert.AreEqual(EBonusAllocationStatus.PartiallyUsed, record2?.BonusAllocation.Status);
            Assert.AreEqual(snapshotDate.AddDays(-2), record2?.BonusAllocation.LastUpdateDate);

            _bonusAllocationRepositoryMock.Verify(mock => mock.GetSnapshotRecordsAsync(
                    It.Is<GetBonusAllocationSnapshotRequest>(r => r.SnapshotDate == snapshotDate),
                    It.IsAny<CancellationToken>()),
                Times.Once);

            _bonusAllocationRepositoryMock.Verify(mock => mock.GetAllocationsAmountsSnapshotAsync(
                    It.Is<GetBonusAllocationsAmountsSnapshotRequest>(r =>
                        r.SnapshotDate == snapshotDate && r.BonusAllocationsIds.Count() == 2),
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }
        
        [TestMethod]
        public async Task TryAllocateAsync_HappyPath()
        {
            //arrange
            var request = new CreateCashBonusAllocationRequest()
            {
                ProductType = EProductType.Futures,
                UserRoleId = 1,
                RegulationType = ERegulationType.CFTC,
            };
            
            _bonusAllocationRepositoryMock
                .Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusAllocationsFilteredRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new GetBonusAllocationsFilteredResult
                {
                    IsSuccess = true,
                    TotalRecords = 1,
                    Records = []
                });
            
            _bonusAllocationRepositoryMock
                .Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusAllocationsFilteredRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new GetBonusAllocationsFilteredResult
                {
                    IsSuccess = true,
                    TotalRecords = 1,
                    Records = []
                });
            
            _cashBonusAllocationProcessorMock
                .Setup(mock => mock.TryAllocateCashBonusAsync(It.IsAny<CreateCashBonusAllocationRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CreateBonusAllocationResult
                {
                    IsSuccess = true,
                    SelectedBonusConfiguration = new BonusConfiguration
                    {
                        BonusType = EBonusType.Cash
                    }
                });

            //act
            var result = await _bonusAllocationService.TryAllocateAsync(request, CancellationToken.None);

            //assert
            Assert.IsTrue(result.IsSuccess);
        }
        
        [TestMethod]
        public async Task TryAllocateAsync_TryAllocateCashBonusAsyncFails_Fails()
        {
            //arrange
            var request = new CreateCashBonusAllocationRequest()
            {
                ProductType = EProductType.Futures,
                UserRoleId = 1,
                RegulationType = ERegulationType.CFTC,
            };
            
            _bonusAllocationRepositoryMock
                .Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusAllocationsFilteredRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new GetBonusAllocationsFilteredResult
                {
                    IsSuccess = true,
                    TotalRecords = 1,
                    Records = []
                });
            
            _bonusAllocationRepositoryMock
                .Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusAllocationsFilteredRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new GetBonusAllocationsFilteredResult
                {
                    IsSuccess = true,
                    TotalRecords = 1,
                    Records = []
                });
            
            _cashBonusAllocationProcessorMock
                .Setup(mock => mock.TryAllocateCashBonusAsync(It.IsAny<CreateCashBonusAllocationRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CreateBonusAllocationResult
                {
                    IsSuccess = false,
                });

            //act
            var result = await _bonusAllocationService.TryAllocateAsync(request, CancellationToken.None);

            //assert
            Assert.IsFalse(result.IsSuccess);
        }
    }
}