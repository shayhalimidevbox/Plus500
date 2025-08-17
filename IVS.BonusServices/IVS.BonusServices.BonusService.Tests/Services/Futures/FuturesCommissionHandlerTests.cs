using AutoMapper;
using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Configuration;
using IVS.BonusServices.BonusService.Model;
using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.BonusServices.BonusService.Model.Configuration;
using IVS.BonusServices.BonusService.Services;
using IVS.BonusServices.BonusService.Services.Futures;
using IVS.Enums;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using ECommissionType = IVS.FuturesTradingServices.Enums.ECommissionType;

namespace IVS.BonusService.Tests.Services.Futures;


[TestClass]
public class FuturesCommissionHandlerTests
{
    private Mock<IBonusAllocationService> _bonusAllocationServiceMock = null!;
    private Mock<IEventsPublisher> _eventsPublisherMock = null!;
    private readonly Mapper _mapper;
    private FuturesCommissionHandler _futuresCommissionHandler = null!;

    public FuturesCommissionHandlerTests()
    {
        _mapper = new Mapper(new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>()));
    }

    [TestInitialize]
    public void Initialize()
    {
        _bonusAllocationServiceMock = new Mock<IBonusAllocationService>();
        _eventsPublisherMock = new Mock<IEventsPublisher>();
        
        _futuresCommissionHandler = new FuturesCommissionHandler(
            _bonusAllocationServiceMock.Object,
            _eventsPublisherMock.Object,
            _mapper,
            NullLogger<FuturesCommissionHandler>.Instance);
    }

    [TestMethod]
    public async Task HandleCommissionEventAsync_HappyPath()
    {
        //arrange
        var configuration = new BonusConfigurationLog()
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
        var expectedAllocation = new BonusAllocation()
        {
            BonusConfigurationId = configuration.BonusConfigurationId,
            Revision = configuration.Revision,
            LastUpdateDate = new DateTime(1999, 9, 9, 9, 9, 9, DateTimeKind.Utc),
            UserRoleId = 12,
            RemainingAmountInUserCurrency = 1,
            CreationDate = new DateTime(1999, 9, 9, 9, 9, 10, DateTimeKind.Utc),
            BonusAllocationId = 2,
            Status = EBonusAllocationStatus.Allocated
        };
        _bonusAllocationServiceMock.Setup(mock => mock.UpdateAsync(It.IsAny<BonusAllocation>(),
                It.IsAny<List<BonusAllocationUpdateRequest>>(), true, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new BonusAllocationUpdateResult()
            {
                IsSuccess = true,
            });
        _bonusAllocationServiceMock.Setup(mock =>
                mock.GetFilteredAsync(It.IsAny<GetBonusAllocationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 1,
                Records = new List<BonusAllocationBundle>
                {
                    new()
                    {
                        BonusAllocation = expectedAllocation,
                        BonusConfigurationLog = configuration
                    }
                }
            });
        var commissionEvent = new FuturesCommission()
        {
            AmountInUsd = 0.3M,
            AmountInUserCurrency = 0.2M,
            CommissionId = 123,
            CreationDate = DateTime.UtcNow,
            Type = ECommissionType.Plus500TradingCommission
        };

        //act
        var futuresUserRoleCommissions = new FuturesUserRoleCommissions()
        {
            Commissions = new[] {commissionEvent},
            UserRoleId = 43,
            TradeId = 1234
        };
        var result = await _futuresCommissionHandler.HandleCommissionEventAsync(futuresUserRoleCommissions);

        //assert
        _bonusAllocationServiceMock.Verify(mock => mock.UpdateAsync(expectedAllocation, It.Is<List<BonusAllocationUpdateRequest>>(
            modifiedAllocations =>
                modifiedAllocations.Any(modifiedAllocation => modifiedAllocation.ModifiedAllocation.BonusAllocationId == expectedAllocation.BonusAllocationId &&
                                                              modifiedAllocation.ModifiedAllocation.RemainingAmountInUserCurrency == expectedAllocation.RemainingAmountInUserCurrency -
                                                              commissionEvent.AmountInUserCurrency &&
                                                              modifiedAllocation.ModifiedAllocation.Status == EBonusAllocationStatus.PartiallyUsed &&
                                                              modifiedAllocation.TriggerId == commissionEvent.CommissionId)), true,It.IsAny<CancellationToken>()),Times.Once);
        Assert.IsFalse(result.ShouldRetry);
        _eventsPublisherMock.Verify(mock => mock.PublishAllocationSummaryAsync(It.IsAny<long>(), It.IsAny<BonusTypeSummary>(), It.IsAny<CancellationToken>()), Times.Once);
        _eventsPublisherMock.Verify(mock => mock.PublishBonusAllocationChange(It.Is<BonusAllocation>(ba => ba.BonusAllocationId == expectedAllocation.BonusAllocationId), EBonusType.CommissionCredit, EProductType.Futures, It.IsAny<CancellationToken>()), Times.Never);
        _eventsPublisherMock.Verify(mock => mock.PublishCommissionRefundAsync(It.Is<BonusAllocation>(allocation => allocation.UserRoleId == expectedAllocation.UserRoleId), commissionEvent.AmountInUserCurrency, EProductType.Futures, futuresUserRoleCommissions.TradeId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [TestMethod]
    public async Task HandleCommissionEventAsync_LiquidationCommissionExclude()
    {
        //arrange
        var configuration = new BonusConfigurationLog()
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
        var expectedAllocation = new BonusAllocation()
        {
            BonusConfigurationId = configuration.BonusConfigurationId,
            Revision = configuration.Revision,
            LastUpdateDate = new DateTime(1999, 9, 9, 9, 9, 9, DateTimeKind.Utc),
            UserRoleId = 12,
            RemainingAmountInUserCurrency = 1,
            CreationDate = new DateTime(1999, 9, 9, 9, 9, 10, DateTimeKind.Utc),
            BonusAllocationId = 2,
            Status = EBonusAllocationStatus.Allocated
        };
        _bonusAllocationServiceMock.Setup(mock => mock.UpdateAsync(It.IsAny<BonusAllocation>(),
                It.IsAny<List<BonusAllocationUpdateRequest>>(),true, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new BonusAllocationUpdateResult()
            {
                IsSuccess = true,
            });
        _bonusAllocationServiceMock.Setup(mock =>
                mock.GetFilteredAsync(It.IsAny<GetBonusAllocationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 1,
                Records = new List<BonusAllocationBundle>
                {
                    new()
                    {
                        BonusAllocation = expectedAllocation,
                        BonusConfigurationLog = configuration
                    }
                }
            });
        var commissionEvent = new FuturesCommission()
        {
            AmountInUsd = 0.3M,
            AmountInUserCurrency = 0.2M,
            CommissionId = 123,
            CreationDate = DateTime.UtcNow,
            Type = ECommissionType.AutoLiquidation
        };

        //act
        var futuresUserRoleCommissions = new FuturesUserRoleCommissions()
        {
            Commissions = new[] { commissionEvent },
            UserRoleId = 43,
            TradeId = 1234
        };
        var result = await _futuresCommissionHandler.HandleCommissionEventAsync(futuresUserRoleCommissions);

        //assert
        _bonusAllocationServiceMock.Verify(mock => mock.UpdateAsync(expectedAllocation, It.IsAny<List<BonusAllocationUpdateRequest>>(), true,It.IsAny<CancellationToken>()), Times.Never);
        Assert.IsFalse(result.ShouldRetry);
        _eventsPublisherMock.Verify(mock => mock.PublishAllocationSummaryAsync(It.IsAny<long>(), It.IsAny<BonusTypeSummary>(), It.IsAny<CancellationToken>()), Times.Never);
        _eventsPublisherMock.Verify(mock => mock.PublishBonusAllocationChange(It.IsAny<BonusAllocation>(), EBonusType.CommissionCredit, EProductType.Futures, It.IsAny<CancellationToken>()), Times.Never);
        _eventsPublisherMock.Verify(mock => mock.PublishCommissionRefundAsync(It.IsAny<BonusAllocation>(), It.IsAny<decimal>(), It.IsAny<EProductType>(), It.IsAny<long>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [TestMethod]
    public async Task HandleCommissionEventAsync_CommissionAmountGreaterThanRemaining()
    {
        //arrange
        var configuration = new BonusConfigurationLog()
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
        var expectedAllocation = new BonusAllocation()
        {
            BonusConfigurationId = configuration.BonusConfigurationId,
            Revision = configuration.Revision,
            LastUpdateDate = new DateTime(1999, 9, 9, 9, 9, 9, DateTimeKind.Utc),
            UserRoleId = 12,
            RemainingAmountInUserCurrency = 0.1M,
            CreationDate = new DateTime(1999, 9, 9, 9, 9, 10, DateTimeKind.Utc),
            BonusAllocationId = 2,
            Status = EBonusAllocationStatus.Allocated
        };
        _bonusAllocationServiceMock.Setup(mock => mock.UpdateAsync(It.IsAny<BonusAllocation>(),
                It.IsAny<List<BonusAllocationUpdateRequest>>(), true,It.IsAny<CancellationToken>()))
            .ReturnsAsync(new BonusAllocationUpdateResult()
            {
                IsSuccess = true,
            });
        _bonusAllocationServiceMock.Setup(mock =>
                mock.GetFilteredAsync(It.IsAny<GetBonusAllocationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 1,
                Records = new List<BonusAllocationBundle>
                {
                    new()
                    {
                        BonusAllocation = expectedAllocation,
                        BonusConfigurationLog = configuration
                    }
                }
            });
        var commissionEvent = new FuturesCommission()
        {
            AmountInUsd = 0.3M,
            AmountInUserCurrency = 0.2M,
            CommissionId = 123,
            CreationDate = DateTime.UtcNow,
            Type = ECommissionType.Plus500TradingCommission
        };

        //act
        var result = await _futuresCommissionHandler.HandleCommissionEventAsync(new FuturesUserRoleCommissions()
        {
            Commissions = new[] {commissionEvent}
        });

        //assert
        _bonusAllocationServiceMock.Verify(mock => mock.UpdateAsync(expectedAllocation, It.Is<List<BonusAllocationUpdateRequest>>(
            modifiedAllocations => modifiedAllocations.Any(modifiedAllocation => 
                modifiedAllocation.ModifiedAllocation.BonusAllocationId == expectedAllocation.BonusAllocationId &&
                modifiedAllocation.ModifiedAllocation.RemainingAmountInUserCurrency == 0 &&
                modifiedAllocation.ModifiedAllocation.Status == EBonusAllocationStatus.Fulfilled && 
                modifiedAllocation.TriggerId == commissionEvent.CommissionId)), true,It.IsAny<CancellationToken>()), Times.Once);
        Assert.AreEqual(false, result.ShouldRetry);
        _eventsPublisherMock.Verify(mock => mock.PublishBonusAllocationChange(It.Is<BonusAllocation>(ba=>ba.BonusAllocationId == expectedAllocation.BonusAllocationId), EBonusType.CommissionCredit, EProductType.Futures, It.IsAny<CancellationToken>()), Times.Once);

    }

    [TestMethod]
    public async Task HandleCommissionEventAsync_Concurrency()
    {
        //arrange
        var configuration = new BonusConfigurationLog()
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
        var expectedAllocation = new BonusAllocation()
        {
            BonusConfigurationId = configuration.BonusConfigurationId,
            Revision = configuration.Revision,
            LastUpdateDate = new DateTime(1999, 9, 9, 9, 9, 9, DateTimeKind.Utc),
            UserRoleId = 12,
            RemainingAmountInUserCurrency = 0.1M,
            CreationDate = new DateTime(1999, 9, 9, 9, 9, 10, DateTimeKind.Utc),
            BonusAllocationId = 2,
            Status = EBonusAllocationStatus.Allocated
        };
        _bonusAllocationServiceMock.Setup(mock => mock.UpdateAsync(It.IsAny<BonusAllocation>(),
                It.IsAny<List<BonusAllocationUpdateRequest>>(), true,It.IsAny<CancellationToken>()))
            .ReturnsAsync(new BonusAllocationUpdateResult()
            {
                IsSuccess = false,
                ErrorType = EBonusAllocationUpdateErrorType.ConcurrencyError
            });
        _bonusAllocationServiceMock.Setup(mock =>
                mock.GetFilteredAsync(It.IsAny<GetBonusAllocationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 1,
                Records = new List<BonusAllocationBundle>
                {
                    new()
                    {
                        BonusAllocation = expectedAllocation,
                        BonusConfigurationLog = configuration
                    }
                }
            });
        var commissionEvent = new FuturesCommission()
        {
            AmountInUsd = 0.3M,
            AmountInUserCurrency = 0.2M,
            CommissionId = 123,
            CreationDate = DateTime.UtcNow,
            Type = ECommissionType.Plus500TradingCommission,
        };
        //act
        var result = await _futuresCommissionHandler.HandleCommissionEventAsync(new FuturesUserRoleCommissions()
        {
            Commissions = new[] {commissionEvent}
        });

        //assert
        _bonusAllocationServiceMock.Verify(mock => mock.UpdateAsync(expectedAllocation, It.Is<List<BonusAllocationUpdateRequest>>(
            modifiedAllocations => modifiedAllocations.Any(modifiedAllocation => 
                modifiedAllocation.ModifiedAllocation.BonusAllocationId == expectedAllocation.BonusAllocationId &&
                modifiedAllocation.ModifiedAllocation.RemainingAmountInUserCurrency == 0 &&
                modifiedAllocation.ModifiedAllocation.Status == EBonusAllocationStatus.Fulfilled && 
                modifiedAllocation.TriggerId == commissionEvent.CommissionId)), true,It.IsAny<CancellationToken>()), Times.Once);
        Assert.IsTrue(result.ShouldRetry);
        _eventsPublisherMock.Verify(mock => mock.PublishAllocationSummaryAsync(expectedAllocation.UserRoleId, It.IsAny<BonusTypeSummary>(), It.IsAny<CancellationToken>()), Times.Never);
        _eventsPublisherMock.Verify(mock => mock.PublishCommissionRefundAsync(It.IsAny<BonusAllocation>(), It.IsAny<decimal>(), It.IsAny<EProductType>(), commissionEvent.CommissionId, It.IsAny<CancellationToken>()), Times.Never);

    }
}