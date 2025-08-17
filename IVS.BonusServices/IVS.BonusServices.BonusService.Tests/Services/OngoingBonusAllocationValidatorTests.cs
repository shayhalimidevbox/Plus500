using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.BonusServices.BonusService.Model.Configuration;
using IVS.BonusServices.BonusService.Repositories;
using IVS.BonusServices.BonusService.Services;
using IVS.FuturesTradingServices.Enums;
using IVS.FuturesTradingServices.FuturesTradingService.Client;
using IVS.FuturesTradingServices.FuturesTradingService.Client.Api.BackOffice.Commissions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using EBonusEventType = IVS.BonusServices.BonusService.Client.Enums.EBonusEventType;
using EBonusType = IVS.BonusServices.BonusService.Client.Enums.EBonusType;

namespace IVS.BonusService.Tests.Services;

[TestClass]
public class OngoingBonusAllocationValidatorTests
{
    private OngoingBonusAllocationValidator _ongoingBonusAllocationValidator = null!;
    private Mock<IBonusAllocationRepository> _bonusAllocationRepositoryMock = null!; 
    private Mock<IFuturesTradingServiceClient> _futuresTradingServiceClientMock = null!; 
    private Mock<INotificationProcessor> _notificationProcessorMock = null!; 

    [TestInitialize]
    public void Initialize()
    {
        _bonusAllocationRepositoryMock = new Mock<IBonusAllocationRepository>(); 
        _futuresTradingServiceClientMock = new Mock<IFuturesTradingServiceClient>(); 
        _notificationProcessorMock = new Mock<INotificationProcessor>(); 

        _ongoingBonusAllocationValidator = new OngoingBonusAllocationValidator(
            _bonusAllocationRepositoryMock.Object,
            _futuresTradingServiceClientMock.Object,
            _notificationProcessorMock.Object);
    }
    
    [TestMethod]
    public async Task CanAllocateOngoingBonus_HappyFlow()
    {
        //arrange
        var configuration = new BonusConfiguration
        {
            Name = "n",
            BonusConfigurationId = 1,
            Revision = 2,
            BonusAmountInUsd = 1,
            EventType = EBonusEventType.OngoingBonus,
            IsEnabled = true,
            TimeToLiveDays = 10,
            BonusType = EBonusType.CommissionCredit,
            SupportAgentMaxPercentage = 15,
            SupportManagerMaxPercentage = 30,
            MaxBonusCountPerUser = 6
        };
        _futuresTradingServiceClientMock
            .Setup(mock => mock.BackOffice.GetTotalCommissionByFilterAsync(
                It.Is<CommissionFilterOptionsApi>(request => !request.CommissionTypes.Contains(ECommissionType.RefundTradingCommission)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetTotalCommissionByFilterResultApi
            {
                IsSuccess = true,
                TotalCommissionInUsd = 20_000
            });
        _futuresTradingServiceClientMock
            .Setup(mock => mock.BackOffice.GetTotalCommissionByFilterAsync(
                It.Is<CommissionFilterOptionsApi>(request => request.CommissionTypes.Contains(ECommissionType.RefundTradingCommission)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetTotalCommissionByFilterResultApi
            {
                IsSuccess = true,
                TotalCommissionInUsd = 0
            });
        _bonusAllocationRepositoryMock
            .Setup(mock => mock.GetFilteredAsync(
                It.IsAny<GetBonusAllocationsFilteredRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 0,
                Records = new List<BonusAllocationBundle>()
            });

        //act
        var result = await _ongoingBonusAllocationValidator.CanAllocateOngoingBonus(configuration, 1, 1, CancellationToken.None);

        //assert
        Assert.IsTrue(result.IsSuccess);
        Assert.IsNull(result.ErrorType);
        Assert.IsNull(result.ErrorMessage);
    }
    
    [TestMethod]
    public async Task CanAllocateOngoingBonus_InviteAFriend_HappyFlow()
    {
        //arrange
        var configuration = new BonusConfiguration
        {
            Name = "n",
            BonusConfigurationId = 1,
            Revision = 2,
            BonusAmountInUsd = 1,
            EventType = EBonusEventType.InviteAFriend,
            IsEnabled = true,
            TimeToLiveDays = 10,
            BonusType = EBonusType.CommissionCredit,
            SupportAgentMaxPercentage = 15,
            SupportManagerMaxPercentage = 30,
            MaxBonusCountPerUser = 6
        };
        _futuresTradingServiceClientMock
            .Setup(mock => mock.BackOffice.GetTotalCommissionByFilterAsync(
                It.Is<CommissionFilterOptionsApi>(request => !request.CommissionTypes.Contains(ECommissionType.RefundTradingCommission)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetTotalCommissionByFilterResultApi
            {
                IsSuccess = true,
                TotalCommissionInUsd = 20_000
            });
        _futuresTradingServiceClientMock
            .Setup(mock => mock.BackOffice.GetTotalCommissionByFilterAsync(
                It.Is<CommissionFilterOptionsApi>(request => request.CommissionTypes.Contains(ECommissionType.RefundTradingCommission)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetTotalCommissionByFilterResultApi
            {
                IsSuccess = true,
                TotalCommissionInUsd = 0
            });
        _bonusAllocationRepositoryMock
            .Setup(mock => mock.GetFilteredAsync(
                It.IsAny<GetBonusAllocationsFilteredRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 0,
                Records = new List<BonusAllocationBundle>()
            });

        //act
        var result = await _ongoingBonusAllocationValidator.CanAllocateOngoingBonus(configuration, 1, 1, CancellationToken.None);

        //assert
        Assert.IsTrue(result.IsSuccess);
        Assert.IsNull(result.ErrorType);
        Assert.IsNull(result.ErrorMessage);
    }
    
    [TestMethod]
    public async Task CanAllocateOngoingBonus_GetTotalCommissionByFilterAsyncFails()
    {
        //arrange
        var configuration = new BonusConfiguration
        {
            Name = "n",
            BonusConfigurationId = 1,
            Revision = 2,
            BonusAmountInUsd = 1,
            EventType = EBonusEventType.OngoingBonus,
            IsEnabled = true,
            TimeToLiveDays = 10,
            BonusType = EBonusType.CommissionCredit,
            SupportAgentMaxPercentage = 15,
            SupportManagerMaxPercentage = 30,
            MaxBonusCountPerUser = 6
        };
        const string errorMessage = "Error";
        _futuresTradingServiceClientMock
            .Setup(mock => mock.BackOffice.GetTotalCommissionByFilterAsync(
                It.IsAny<CommissionFilterOptionsApi>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetTotalCommissionByFilterResultApi
            {
                IsSuccess = false, 
                ErrorMessage = errorMessage,
                ErrorType = EGeneralErrorType.ValidationError
            });
        _bonusAllocationRepositoryMock
            .Setup(mock => mock.GetFilteredAsync(
                It.IsAny<GetBonusAllocationsFilteredRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 0,
                Records = new List<BonusAllocationBundle>()
            });

        //act
        var result = await _ongoingBonusAllocationValidator.CanAllocateOngoingBonus(configuration, 1, 1, CancellationToken.None);

        //assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(EGeneralErrorType.ValidationError, result.ErrorType);
        Assert.AreEqual(errorMessage, result.ErrorMessage);
    }
    
    [TestMethod]
    public async Task CanAllocateOngoingBonus_InviteAFriend_GetTotalCommissionByFilterAsyncFails()
    {
        //arrange
        var configuration = new BonusConfiguration
        {
            Name = "n",
            BonusConfigurationId = 1,
            Revision = 2,
            BonusAmountInUsd = 1,
            EventType = EBonusEventType.InviteAFriend,
            IsEnabled = true,
            TimeToLiveDays = 10,
            BonusType = EBonusType.CommissionCredit,
            SupportAgentMaxPercentage = 15,
            SupportManagerMaxPercentage = 30,
            MaxBonusCountPerUser = 6
        };
        const string errorMessage = "Error";
        _futuresTradingServiceClientMock
            .Setup(mock => mock.BackOffice.GetTotalCommissionByFilterAsync(
                It.IsAny<CommissionFilterOptionsApi>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetTotalCommissionByFilterResultApi
            {
                IsSuccess = false, 
                ErrorMessage = errorMessage,
                ErrorType = EGeneralErrorType.ValidationError
            });
        _bonusAllocationRepositoryMock
            .Setup(mock => mock.GetFilteredAsync(
                It.IsAny<GetBonusAllocationsFilteredRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 0,
                Records = new List<BonusAllocationBundle>()
            });

        //act
        var result = await _ongoingBonusAllocationValidator.CanAllocateOngoingBonus(configuration, 1, 1, CancellationToken.None);

        //assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(EGeneralErrorType.ValidationError, result.ErrorType);
        Assert.AreEqual(errorMessage, result.ErrorMessage);
    }

    
    [TestMethod]
    public async Task CanAllocateOngoingBonus_BonusAmountTooHigh()
    {
        //arrange
        var configuration = new BonusConfiguration
        {
            Name = "n",
            BonusConfigurationId = 1,
            Revision = 2,
            BonusAmountInUsd = 2_000,
            EventType = EBonusEventType.OngoingBonus,
            IsEnabled = true,
            TimeToLiveDays = 10,
            BonusType = EBonusType.CommissionCredit,
            SupportAgentMaxPercentage = 15,
            SupportManagerMaxPercentage = 30,
            MaxBonusCountPerUser = 6
        };
        _futuresTradingServiceClientMock
            .Setup(mock => mock.BackOffice.GetTotalCommissionByFilterAsync(
                It.Is<CommissionFilterOptionsApi>(request => !request.CommissionTypes.Contains(ECommissionType.RefundTradingCommission)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetTotalCommissionByFilterResultApi
            {
                IsSuccess = true,
                TotalCommissionInUsd = 10_000
            });
        _futuresTradingServiceClientMock
            .Setup(mock => mock.BackOffice.GetTotalCommissionByFilterAsync(
                It.Is<CommissionFilterOptionsApi>(request => request.CommissionTypes.Contains(ECommissionType.RefundTradingCommission)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetTotalCommissionByFilterResultApi
            {
                IsSuccess = true,
                TotalCommissionInUsd = 0
            });
        _bonusAllocationRepositoryMock
            .Setup(mock => mock.GetFilteredAsync(
                It.IsAny<GetBonusAllocationsFilteredRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 0,
                Records = new List<BonusAllocationBundle>()
            });
        const string errorMessage = "Bonus amount is more than allowed percentage from the commissions in the last 30 days!";

        //act
        var result = await _ongoingBonusAllocationValidator.CanAllocateOngoingBonus(configuration, 1, 15, CancellationToken.None);

        //assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(EGeneralErrorType.ValidationError, result.ErrorType);
        Assert.AreEqual(errorMessage, result.ErrorMessage);
    }
    
    [TestMethod]
    public async Task CanAllocateOngoingBonus_UserAllocatedTheConfigurationMaxAllowedTimes()
    {
        //arrange
        var configuration = new BonusConfiguration
        {
            Name = "n",
            BonusConfigurationId = 1,
            Revision = 2,
            BonusAmountInUsd = 1,
            EventType = EBonusEventType.OngoingBonus,
            IsEnabled = true,
            TimeToLiveDays = 10,
            BonusType = EBonusType.CommissionCredit,
            SupportAgentMaxPercentage = 15,
            SupportManagerMaxPercentage = 30,
            MaxBonusCountPerUser = 1
        };
        _futuresTradingServiceClientMock
            .Setup(mock => mock.BackOffice.GetTotalCommissionByFilterAsync(
                It.Is<CommissionFilterOptionsApi>(request => !request.CommissionTypes.Contains(ECommissionType.RefundTradingCommission)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetTotalCommissionByFilterResultApi
            {
                IsSuccess = true,
                TotalCommissionInUsd = 20_000
            });
        _futuresTradingServiceClientMock
            .Setup(mock => mock.BackOffice.GetTotalCommissionByFilterAsync(
                It.Is<CommissionFilterOptionsApi>(request => request.CommissionTypes.Contains(ECommissionType.RefundTradingCommission)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetTotalCommissionByFilterResultApi
            {
                IsSuccess = true,
                TotalCommissionInUsd = 0
            });
        _bonusAllocationRepositoryMock
            .Setup(mock => mock.GetFilteredAsync(
                It.IsAny<GetBonusAllocationsFilteredRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 1,
                Records = [new BonusAllocationBundle
                {
                    BonusAllocation = new BonusAllocation
                    {
                        BonusConfigurationId = 1,
                        Status = EBonusAllocationStatus.Fulfilled
                    }
                }]
            });
        const string errorMessage = "User has reached the maximum number of bonuses from this configuration!";

        //act
        var result = await _ongoingBonusAllocationValidator.CanAllocateOngoingBonus(configuration, 1, 15, CancellationToken.None);

        //assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(EGeneralErrorType.ValidationError, result.ErrorType);
        Assert.AreEqual(errorMessage, result.ErrorMessage);
    }
    
    [TestMethod]
    public async Task CanAllocateOngoingBonus_MaxAllowedPercentageIsNull_NoLimit()
    {
        //arrange
        var configuration = new BonusConfiguration
        {
            Name = "n",
            BonusConfigurationId = 1,
            Revision = 2,
            BonusAmountInUsd = 1,
            EventType = EBonusEventType.OngoingBonus,
            IsEnabled = true,
            TimeToLiveDays = 10,
            BonusType = EBonusType.CommissionCredit,
            MaxBonusCountPerUser = 6
        };
        _futuresTradingServiceClientMock
            .Setup(mock => mock.BackOffice.GetTotalCommissionByFilterAsync(
                It.Is<CommissionFilterOptionsApi>(request => !request.CommissionTypes.Contains(ECommissionType.RefundTradingCommission)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetTotalCommissionByFilterResultApi
            {
                IsSuccess = true,
                TotalCommissionInUsd = 1
            });
        _futuresTradingServiceClientMock
            .Setup(mock => mock.BackOffice.GetTotalCommissionByFilterAsync(
                It.Is<CommissionFilterOptionsApi>(request => request.CommissionTypes.Contains(ECommissionType.RefundTradingCommission)),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetTotalCommissionByFilterResultApi
            {
                IsSuccess = true,
                TotalCommissionInUsd = 10_000
            });
        _bonusAllocationRepositoryMock
            .Setup(mock => mock.GetFilteredAsync(
                It.IsAny<GetBonusAllocationsFilteredRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 0,
                Records = new List<BonusAllocationBundle>()
            });

        //act
        var result = await _ongoingBonusAllocationValidator.CanAllocateOngoingBonus(configuration, 1, null, CancellationToken.None);

        //assert
        Assert.IsTrue(result.IsSuccess);
        Assert.IsNull(result.ErrorType);
        Assert.IsNull(result.ErrorMessage);
    }
}