using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.BonusServices.BonusService.Model.Configuration;
using IVS.BonusServices.BonusService.Services;
using IVS.BonusServices.BonusService.Services.Expiry;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace IVS.BonusService.Tests.Services;

[TestClass]
public class AllocationPreExpiryIterationProcessorTests
{
    private Mock<IBonusAllocationService> _bonusAllocationServiceMock = null!;
    private Mock<ITaskRunRegistry> _taskRunRegistryMock = null!;
    private Mock<INotificationProcessor> _notificationProcessorMock = null!;
    private AllocationPreExpiryIterationProcessor _preExpiryIterationProcessor = null!;
    private const int PRE_EXPIRY_NOTIFICATION_DAYS = 7;

    [TestInitialize]
    public void Initialize()
    {
        _bonusAllocationServiceMock = new Mock<IBonusAllocationService>();
        _taskRunRegistryMock = new Mock<ITaskRunRegistry>();
        _taskRunRegistryMock.Setup(mock =>
                mock.TryRegisterForTaskRunAsync(It.IsAny<string>(), It.IsAny<TimeSpan>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _notificationProcessorMock = new Mock<INotificationProcessor>();
        _preExpiryIterationProcessor = new AllocationPreExpiryIterationProcessor(_bonusAllocationServiceMock.Object,
            _taskRunRegistryMock.Object, _notificationProcessorMock.Object);
    }

    [TestMethod]
    public async Task ExecuteAsync_InPreExpiryNotificationWindow()
    {
        //arrange
        var bonusAllocationBundle = new BonusAllocationBundle()
        {
            BonusAllocation = new BonusAllocation()
            {
                BonusAllocationId = 1,
                ExpiryDate = DateTime.UtcNow.AddDays(PRE_EXPIRY_NOTIFICATION_DAYS)
            },
            BonusConfigurationLog = new BonusConfigurationLog()
            {
                BonusType = EBonusType.CommissionCredit
            }
        };
        _bonusAllocationServiceMock.Setup(mock => mock.GetFilteredAsync(It.Is<GetBonusAllocationsFilteredRequest>(
                    request =>
                        request.Status == EBonusAllocationStatusExtensions.Active),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 1,
                Records = new List<BonusAllocationBundle>
                {
                    bonusAllocationBundle
                }
            });

        //act
        var preExpiryStartWindow = DateTime.UtcNow.AddMinutes(-30);
        var preExpiryWindowLength = TimeSpan.FromHours(1);
        await _preExpiryIterationProcessor.ExecuteAsync("expiry", preExpiryStartWindow, preExpiryWindowLength, CancellationToken.None);

        //assert
        _notificationProcessorMock.Verify(mock =>
            mock.SendBonusPreExpiryNotificationAsync(bonusAllocationBundle.BonusAllocation,
                bonusAllocationBundle.BonusConfigurationLog.EventType, It.IsAny<CancellationToken>()), Times.Once);
    }

    [TestMethod]
    public async Task ExecuteAsync_OutsidePreExpiryNotificationWindow()
    {
        //arrange
        var bonusAllocationBundle = new BonusAllocationBundle()
        {
            BonusAllocation = new BonusAllocation()
            {
                BonusAllocationId = 1,
                ExpiryDate = DateTime.UtcNow.AddDays(PRE_EXPIRY_NOTIFICATION_DAYS + 1)
            },
            BonusConfigurationLog = new BonusConfigurationLog()
            {
                BonusType = EBonusType.CommissionCredit
            }
        };
        _bonusAllocationServiceMock.Setup(mock => mock.GetFilteredAsync(It.Is<GetBonusAllocationsFilteredRequest>(
                    request =>
                        request.Status == EBonusAllocationStatusExtensions.Active),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 1,
                Records = new List<BonusAllocationBundle>
                {
                    bonusAllocationBundle
                }
            });

        //act
        var preExpiryStartWindow = DateTime.UtcNow.AddMinutes(-30);
        var preExpiryWindowLength = TimeSpan.FromHours(1);
        await _preExpiryIterationProcessor.ExecuteAsync("expiry", preExpiryStartWindow, preExpiryWindowLength, CancellationToken.None);

        //assert
        _notificationProcessorMock.Verify(mock =>
            mock.SendBonusPreExpiryNotificationAsync(It.IsAny<BonusAllocation>(), It.IsAny<EBonusEventType>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [TestMethod]
    public async Task ExecuteAsync_InitialDepositWithBonusCodeAndNonBonusCode_SameExpiryDate_SendsOneGroupedNotification()
    {
        //arrange
        var expiryDate = DateTime.UtcNow.AddDays(PRE_EXPIRY_NOTIFICATION_DAYS);
        var userRoleId = 123L;
        
        var bonusCodeAllocation = new BonusAllocationBundle()
        {
            BonusAllocation = new BonusAllocation()
            {
                BonusAllocationId = 1,
                UserRoleId = userRoleId,
                ExpiryDate = expiryDate,
                RemainingAmountInUserCurrency = 100m
            },
            BonusConfigurationLog = new BonusConfigurationLog()
            {
                EventType = EBonusEventType.InitialDeposit,
                BonusType = EBonusType.CommissionCredit,
                BonusCode = "BONUS123"
            }
        };

        var nonBonusCodeAllocation = new BonusAllocationBundle()
        {
            BonusAllocation = new BonusAllocation()
            {
                BonusAllocationId = 2,
                UserRoleId = userRoleId,
                ExpiryDate = expiryDate,
                RemainingAmountInUserCurrency = 200m
            },
            BonusConfigurationLog = new BonusConfigurationLog()
            {
                EventType = EBonusEventType.InitialDeposit,
                BonusType = EBonusType.CommissionCredit,
                BonusCode = null
            }
        };

        _bonusAllocationServiceMock.Setup(mock => mock.GetFilteredAsync(It.Is<GetBonusAllocationsFilteredRequest>(
                    request =>
                        request.Status == EBonusAllocationStatusExtensions.Active),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 2,
                Records = new List<BonusAllocationBundle>
                {
                    bonusCodeAllocation,
                    nonBonusCodeAllocation
                }
            });

        //act
        var preExpiryStartWindow = DateTime.UtcNow.AddMinutes(-30);
        var preExpiryWindowLength = TimeSpan.FromHours(1);
        await _preExpiryIterationProcessor.ExecuteAsync("expiry", preExpiryStartWindow, preExpiryWindowLength, CancellationToken.None);

        //assert
        _notificationProcessorMock.Verify(mock =>
            mock.SendBonusPreExpiryNotificationForMultipleAllocationsAsync(
                It.Is<IEnumerable<BonusAllocationBundle>>(allocations => 
                    allocations.Count() == 2 && 
                    allocations.Any(a => a.BonusConfigurationLog.BonusCode == "BONUS123") &&
                    allocations.Any(a => string.IsNullOrEmpty(a.BonusConfigurationLog.BonusCode))),
                EBonusEventType.InitialDeposit, 
                It.IsAny<CancellationToken>()), 
            Times.Once);

        // Verify that individual notifications are NOT sent
        _notificationProcessorMock.Verify(mock =>
            mock.SendBonusPreExpiryNotificationAsync(It.IsAny<BonusAllocation>(), It.IsAny<EBonusEventType>(), It.IsAny<CancellationToken>()), 
            Times.Never);
    }

    [TestMethod]
    public async Task ExecuteAsync_InitialDepositWithBonusCodeAndNonBonusCode_DifferentExpiryDates_SendsIndividualNotifications()
    {
        //arrange
        var expiryDate1 = DateTime.UtcNow.AddDays(PRE_EXPIRY_NOTIFICATION_DAYS);
        var expiryDate2 = DateTime.UtcNow.AddDays(PRE_EXPIRY_NOTIFICATION_DAYS + 1);
        var userRoleId = 123L;
        
        var bonusCodeAllocation = new BonusAllocationBundle()
        {
            BonusAllocation = new BonusAllocation()
            {
                BonusAllocationId = 1,
                UserRoleId = userRoleId,
                ExpiryDate = expiryDate1,
                RemainingAmountInUserCurrency = 100m
            },
            BonusConfigurationLog = new BonusConfigurationLog()
            {
                EventType = EBonusEventType.InitialDeposit,
                BonusType = EBonusType.CommissionCredit,
                BonusCode = "BONUS123"
            }
        };

        var nonBonusCodeAllocation = new BonusAllocationBundle()
        {
            BonusAllocation = new BonusAllocation()
            {
                BonusAllocationId = 2,
                UserRoleId = userRoleId,
                ExpiryDate = expiryDate2,
                RemainingAmountInUserCurrency = 200m
            },
            BonusConfigurationLog = new BonusConfigurationLog()
            {
                EventType = EBonusEventType.InitialDeposit,
                BonusType = EBonusType.CommissionCredit,
                BonusCode = null
            }
        };

        _bonusAllocationServiceMock.Setup(mock => mock.GetFilteredAsync(It.Is<GetBonusAllocationsFilteredRequest>(
                    request =>
                        request.Status == EBonusAllocationStatusExtensions.Active),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 2,
                Records = new List<BonusAllocationBundle>
                {
                    bonusCodeAllocation,
                    nonBonusCodeAllocation
                }
            });

        //act
        var preExpiryStartWindow = DateTime.UtcNow.AddMinutes(-30);
        var preExpiryWindowLength = TimeSpan.FromHours(1);
        await _preExpiryIterationProcessor.ExecuteAsync("expiry", preExpiryStartWindow, preExpiryWindowLength, CancellationToken.None);

        //assert
        // Verify that individual notifications are sent for each allocation
        _notificationProcessorMock.Verify(mock =>
            mock.SendBonusPreExpiryNotificationAsync(bonusCodeAllocation.BonusAllocation,
                bonusCodeAllocation.BonusConfigurationLog.EventType, It.IsAny<CancellationToken>()), Times.Once);
        
        _notificationProcessorMock.Verify(mock =>
            mock.SendBonusPreExpiryNotificationAsync(nonBonusCodeAllocation.BonusAllocation,
                nonBonusCodeAllocation.BonusConfigurationLog.EventType, It.IsAny<CancellationToken>()), Times.Once);

        // Verify that grouped notification is NOT sent
        _notificationProcessorMock.Verify(mock =>
            mock.SendBonusPreExpiryNotificationForMultipleAllocationsAsync(It.IsAny<IEnumerable<BonusAllocationBundle>>(), 
                It.IsAny<EBonusEventType>(), It.IsAny<CancellationToken>()), 
            Times.Never);
    }

    [TestMethod]
    public async Task ExecuteAsync_NonInitialDepositBonuses_SendsIndividualNotifications()
    {
        //arrange
        var expiryDate = DateTime.UtcNow.AddDays(PRE_EXPIRY_NOTIFICATION_DAYS);
        var userRoleId = 123L;
        
        var ongoingBonusAllocation = new BonusAllocationBundle()
        {
            BonusAllocation = new BonusAllocation()
            {
                BonusAllocationId = 1,
                UserRoleId = userRoleId,
                ExpiryDate = expiryDate,
                RemainingAmountInUserCurrency = 100m
            },
            BonusConfigurationLog = new BonusConfigurationLog()
            {
                EventType = EBonusEventType.OngoingBonus,
                BonusType = EBonusType.CommissionCredit,
                BonusCode = "BONUS123"
            }
        };

        var inviteAFriendAllocation = new BonusAllocationBundle()
        {
            BonusAllocation = new BonusAllocation()
            {
                BonusAllocationId = 2,
                UserRoleId = userRoleId,
                ExpiryDate = expiryDate,
                RemainingAmountInUserCurrency = 200m
            },
            BonusConfigurationLog = new BonusConfigurationLog()
            {
                EventType = EBonusEventType.InviteAFriend,
                BonusType = EBonusType.CommissionCredit,
                BonusCode = null
            }
        };

        _bonusAllocationServiceMock.Setup(mock => mock.GetFilteredAsync(It.Is<GetBonusAllocationsFilteredRequest>(
                    request =>
                        request.Status == EBonusAllocationStatusExtensions.Active),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 2,
                Records = new List<BonusAllocationBundle>
                {
                    ongoingBonusAllocation,
                    inviteAFriendAllocation
                }
            });

        //act
        var preExpiryStartWindow = DateTime.UtcNow.AddMinutes(-30);
        var preExpiryWindowLength = TimeSpan.FromHours(1);
        await _preExpiryIterationProcessor.ExecuteAsync("expiry", preExpiryStartWindow, preExpiryWindowLength, CancellationToken.None);

        //assert
        // Verify that individual notifications are sent for each allocation
        _notificationProcessorMock.Verify(mock =>
            mock.SendBonusPreExpiryNotificationAsync(ongoingBonusAllocation.BonusAllocation,
                ongoingBonusAllocation.BonusConfigurationLog.EventType, It.IsAny<CancellationToken>()), Times.Once);
        
        _notificationProcessorMock.Verify(mock =>
            mock.SendBonusPreExpiryNotificationAsync(inviteAFriendAllocation.BonusAllocation,
                inviteAFriendAllocation.BonusConfigurationLog.EventType, It.IsAny<CancellationToken>()), Times.Once);

        // Verify that grouped notification is NOT sent
        _notificationProcessorMock.Verify(mock =>
            mock.SendBonusPreExpiryNotificationForMultipleAllocationsAsync(It.IsAny<IEnumerable<BonusAllocationBundle>>(), 
                It.IsAny<EBonusEventType>(), It.IsAny<CancellationToken>()), 
            Times.Never);
    }
}