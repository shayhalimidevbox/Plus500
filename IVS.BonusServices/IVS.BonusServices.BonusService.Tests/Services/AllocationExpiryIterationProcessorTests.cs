using AutoMapper;
using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Configuration;
using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.BonusServices.BonusService.Model.Configuration;
using IVS.BonusServices.BonusService.Services;
using IVS.BonusServices.BonusService.Services.Expiry;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace IVS.BonusService.Tests.Services;

[TestClass]
public class AllocationExpiryIterationProcessorTests
{
    private Mock<IBonusAllocationService> _allocationServiceMock = null!;
    private Mock<ITaskRunRegistry> _taskRunRegistryMock = null!;
    private readonly IMapper _mapper;
    private Mock<IEventsPublisher> _eventPublisherMock = null!;
    private AllocationExpiryIterationProcessor _allocationExpiryProcessor = null!;
    private Mock<INotificationProcessor> _notificationProcessorMock = null!;

    public AllocationExpiryIterationProcessorTests()
    {
        _mapper = new Mapper(new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>()));
    }

    [TestInitialize]
    public void Initialize()
    {
        _allocationServiceMock = new Mock<IBonusAllocationService>();
        _taskRunRegistryMock = new Mock<ITaskRunRegistry>();
        _taskRunRegistryMock.Setup(mock =>
                mock.TryRegisterForTaskRunAsync(It.IsAny<string>(), It.IsAny<TimeSpan>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _eventPublisherMock = new Mock<IEventsPublisher>();
        _notificationProcessorMock = new Mock<INotificationProcessor>();

        _allocationExpiryProcessor = new AllocationExpiryIterationProcessor(
            _allocationServiceMock.Object,
            _taskRunRegistryMock.Object,
            NullLogger<AllocationExpiryIterationProcessor>.Instance,
            _mapper,
            _eventPublisherMock.Object,
            _notificationProcessorMock.Object);
    }

    [TestMethod]
    public async Task ExecuteInPeriodAsync_MoveToExpired()
    {
        //arrange
        var bonusAllocationBundle = new BonusAllocationBundle()
        {
            BonusAllocation = new BonusAllocation()
            {
                BonusAllocationId = 123,
                Status = EBonusAllocationStatus.PartiallyUsed,
                ExpiryDate = new DateTime(1999, 9, 9, 9, 9, 9, DateTimeKind.Utc)
            },
            BonusConfigurationLog = new BonusConfigurationLog()
            {
                EventType = EBonusEventType.InitialDeposit
            }
        };
        _allocationServiceMock.Setup(mock =>
                mock.GetFilteredAsync(
                    It.Is<GetBonusAllocationsFilteredRequest>(request =>
                        request.Status == EBonusAllocationStatusExtensions.Active),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 1,
                Records = new List<BonusAllocationBundle>()
                {
                    bonusAllocationBundle
                }
            });
        _allocationServiceMock.Setup(mock => mock.UpdateAsync(It.IsAny<BonusAllocation>(), It.IsAny<List<BonusAllocationUpdateRequest>>(), true,It.IsAny<CancellationToken>()))
            .ReturnsAsync(new BonusAllocationUpdateResult()
            {
                IsSuccess = true
            });
        
        //act
        await _allocationExpiryProcessor.ExecuteAsync("expiry", TimeSpan.FromHours(3), CancellationToken.None);


        //assert
        _allocationServiceMock.Verify(mock => mock.UpdateAsync(It.IsAny<BonusAllocation>(), It.Is<List<BonusAllocationUpdateRequest>>(
            allocations =>
                allocations.Any(allocation => 
            allocation.ModifiedAllocation.BonusAllocationId == bonusAllocationBundle.BonusAllocation.BonusAllocationId &&
            allocation.ModifiedAllocation.Status == EBonusAllocationStatus.Expired)),true,  It.IsAny<CancellationToken>()), Times.Once);
        _eventPublisherMock.Verify(mock => mock.PublishAllocationSummaryAsync(bonusAllocationBundle.BonusAllocation.UserRoleId, It.Is<BonusTypeSummary>(summary =>
            summary.ActiveBonusAmount == 0 &&
            summary.BonusType == bonusAllocationBundle.BonusConfigurationLog.BonusType), It.IsAny<CancellationToken>()), Times.Once);
        _notificationProcessorMock.Verify(mock => mock.SendBonusExpiryNotificationAsync(It.IsAny<BonusAllocation>(), It.IsAny<EBonusEventType>(), It.IsAny<CancellationToken>()), Times.Once);

    }

    [TestMethod]
    public async Task ExecuteInPeriodAsync_NotExpiredAllocations()
    {
        //arrange
        _allocationServiceMock.Setup(mock =>
                mock.GetFilteredAsync(
                    It.Is<GetBonusAllocationsFilteredRequest>(request =>
                        request.Status == EBonusAllocationStatusExtensions.Active),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 0,
                Records = new List<BonusAllocationBundle>()
            });
        _allocationServiceMock.Setup(mock => mock.UpdateAsync(It.IsAny<BonusAllocation>(), It.IsAny<List<BonusAllocationUpdateRequest>>(), true,It.IsAny<CancellationToken>()))
            .ReturnsAsync(new BonusAllocationUpdateResult()
            {
                IsSuccess = true
            });

        //act
        await _allocationExpiryProcessor.ExecuteAsync("expiry", TimeSpan.FromHours(3), CancellationToken.None);


        //assert
        _allocationServiceMock.Verify(mock => mock.UpdateAsync(It.IsAny<BonusAllocation>(), It.IsAny<List<BonusAllocationUpdateRequest>>(), true,It.IsAny<CancellationToken>()), Times.Never);
    }
}