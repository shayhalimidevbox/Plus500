using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.BonusServices.BonusService.Model.Configuration;
using IVS.BonusServices.BonusService.Services;
using IVS.Enums;
using IVS.FuturesTradingServices.Enums;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using EBonusEventType = IVS.BonusServices.BonusService.Client.Enums.EBonusEventType;
using EBonusType = IVS.BonusServices.BonusService.Client.Enums.EBonusType;

namespace IVS.BonusService.Tests.Services;

[TestClass]
public class OngoingBonusAllocationProcessorTests
{
    private OngoingBonusAllocationProcessor _ongoingBonusAllocationProcessor = null!;
    private Mock<IBonusConfigurationService> _configurationServiceMock = null!; 
    private Mock<IOngoingBonusAllocationValidator> _ongoingBonusAllocationValidatorMock = null!; 

    [TestInitialize]
    public void Initialize()
    {
        _configurationServiceMock = new Mock<IBonusConfigurationService>(); 
        _ongoingBonusAllocationValidatorMock = new Mock<IOngoingBonusAllocationValidator>(); 

        _ongoingBonusAllocationProcessor = new OngoingBonusAllocationProcessor(
            _configurationServiceMock.Object,
            _ongoingBonusAllocationValidatorMock.Object, 
            NullLogger<OngoingBonusAllocationProcessor>.Instance);
    }
    
    [TestMethod]
    public async Task TryAllocateOngoingBonusAsync_HappyFlow()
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
        _configurationServiceMock
            .Setup(mock => mock.GetFilteredAsync(
                    It.IsAny<GetBonusConfigurationsFilteredRequest>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync([configuration]);
        _ongoingBonusAllocationValidatorMock
            .Setup(mock => mock.CanAllocateOngoingBonus(
                    It.IsAny<BonusConfiguration>(),
                    It.IsAny<long>(),
                    It.IsAny<decimal>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CanAllocateOngoingBonusResult()
            {
                IsSuccess = true
            });

        var createOngoingBonusAllocationRequest = new CreateOngoingBonusAllocationRequest()
        {
            UserRoleId = 12,
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusConfigurationId = 1,
            AdminPermissionLevel = EAdminPermissionLevel.BonusSupport,
            Comment = "My Long Comment"
        };

        //act
        var result = await _ongoingBonusAllocationProcessor.TryAllocateOngoingBonusAsync(createOngoingBonusAllocationRequest, CancellationToken.None);

        //assert
        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(configuration, result.SelectedBonusConfiguration);
        Assert.IsNull(result.EligibleBonusType);
    }
    
    [TestMethod]
    public async Task TryAllocateOngoingBonusAsync_InviteAFriend_HappyFlow()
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
        _configurationServiceMock
            .Setup(mock => mock.GetFilteredAsync(
                It.IsAny<GetBonusConfigurationsFilteredRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([configuration]);
        _ongoingBonusAllocationValidatorMock
            .Setup(mock => mock.CanAllocateOngoingBonus(
                It.IsAny<BonusConfiguration>(),
                It.IsAny<long>(),
                It.IsAny<decimal>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CanAllocateOngoingBonusResult()
            {
                IsSuccess = true
            });

        var createOngoingBonusAllocationRequest = new CreateOngoingBonusAllocationRequest()
        {
            UserRoleId = 12,
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusConfigurationId = 1,
            AdminPermissionLevel = EAdminPermissionLevel.BonusSupport,
            Comment = "My Long Comment"
        };

        //act
        var result = await _ongoingBonusAllocationProcessor.TryAllocateOngoingBonusAsync(createOngoingBonusAllocationRequest, CancellationToken.None);

        //assert
        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(configuration, result.SelectedBonusConfiguration);
        Assert.IsNull(result.EligibleBonusType);
    }
    
    [TestMethod]
    public async Task TryAllocateOngoingBonusAsync_BonusConfigurationAdminPermission_MaxAllowedPercentageIsNull()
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
        _configurationServiceMock
            .Setup(mock => mock.GetFilteredAsync(
                It.IsAny<GetBonusConfigurationsFilteredRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([configuration]);
        _ongoingBonusAllocationValidatorMock
            .Setup(mock => mock.CanAllocateOngoingBonus(
                It.IsAny<BonusConfiguration>(),
                It.IsAny<long>(),
                It.IsAny<decimal?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CanAllocateOngoingBonusResult()
            {
                IsSuccess = true
            });

        var createOngoingBonusAllocationRequest = new CreateOngoingBonusAllocationRequest()
        {
            UserRoleId = 12,
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusConfigurationId = 1,
            AdminPermissionLevel = EAdminPermissionLevel.BonusConfigurationAdmin,
            Comment = "My Long Comment"
        };

        //act
        var result = await _ongoingBonusAllocationProcessor.TryAllocateOngoingBonusAsync(createOngoingBonusAllocationRequest, CancellationToken.None);

        //assert
        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(configuration, result.SelectedBonusConfiguration);
        Assert.IsNull(result.EligibleBonusType);
        _ongoingBonusAllocationValidatorMock.Verify(
            x => x.CanAllocateOngoingBonus(
                It.IsAny<BonusConfiguration>(),
                It.IsAny<long>(),
                It.Is<decimal?>(p => p == null),  // Ensure null is passed
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
    
    [TestMethod]
    public async Task TryAllocateOngoingBonusAsync_SystemPermission_MaxAllowedPercentageIsNull()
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
        _configurationServiceMock
            .Setup(mock => mock.GetFilteredAsync(
                It.IsAny<GetBonusConfigurationsFilteredRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([configuration]);
        _ongoingBonusAllocationValidatorMock
            .Setup(mock => mock.CanAllocateOngoingBonus(
                It.IsAny<BonusConfiguration>(),
                It.IsAny<long>(),
                It.IsAny<decimal?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CanAllocateOngoingBonusResult()
            {
                IsSuccess = true
            });

        var createOngoingBonusAllocationRequest = new CreateOngoingBonusAllocationRequest()
        {
            UserRoleId = 12,
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusConfigurationId = 1,
            AdminPermissionLevel = EAdminPermissionLevel.System,
            Comment = "My Long Comment"
        };

        //act
        var result = await _ongoingBonusAllocationProcessor.TryAllocateOngoingBonusAsync(createOngoingBonusAllocationRequest, CancellationToken.None);

        //assert
        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(configuration, result.SelectedBonusConfiguration);
        Assert.IsNull(result.EligibleBonusType);
        _ongoingBonusAllocationValidatorMock.Verify(
            x => x.CanAllocateOngoingBonus(
                It.IsAny<BonusConfiguration>(),
                It.IsAny<long>(),
                It.Is<decimal?>(p => p == null),  // Ensure null is passed
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
    
    [TestMethod]
    public async Task TryAllocateOngoingBonusAsync_BonusConfigurationIdNotFound()
    {
        //arrange
        _configurationServiceMock
            .Setup(mock => mock.GetFilteredAsync(
                It.IsAny<GetBonusConfigurationsFilteredRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        
        var createOngoingBonusAllocationRequest = new CreateOngoingBonusAllocationRequest()
        {
            UserRoleId = 12,
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusConfigurationId = 1,
            AdminPermissionLevel = EAdminPermissionLevel.BonusSupport,
            Comment = "My Long Comment"
        };

        const string expectedErrorMessage = "Bonus configuration not found or found more than one bonus configuration with the same id.";

        //act
        var result = await _ongoingBonusAllocationProcessor.TryAllocateOngoingBonusAsync(createOngoingBonusAllocationRequest, CancellationToken.None);

        //assert
        Assert.IsFalse(result.IsSuccess);
        Assert.IsNull(result.SelectedBonusConfiguration);
        Assert.IsNull(result.EligibleBonusType);
        Assert.AreEqual(expectedErrorMessage, result.ErrorMessage);
        Assert.AreEqual(EGeneralErrorType.ValidationError, result.ErrorType);
    }
    
    [TestMethod]
    public async Task TryAllocateOngoingBonusAsync_BonusAllocationFailsValidation()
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
        _configurationServiceMock
            .Setup(mock => mock.GetFilteredAsync(
                It.IsAny<GetBonusConfigurationsFilteredRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([configuration]);
        
        const string expectedErrorMessage = "validation failed.";
        const string expectedErrorMessagePrefix = "Cannot allocate bonus - validation failed. ";
        _ongoingBonusAllocationValidatorMock
            .Setup(mock => mock.CanAllocateOngoingBonus(
                It.IsAny<BonusConfiguration>(),
                It.IsAny<long>(),
                It.IsAny<decimal>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CanAllocateOngoingBonusResult()
            {
                IsSuccess = false,
                ErrorMessage = expectedErrorMessage,
                ErrorType = EGeneralErrorType.ValidationError
            });

        var createOngoingBonusAllocationRequest = new CreateOngoingBonusAllocationRequest()
        {
            UserRoleId = 12,
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusConfigurationId = 1,
            AdminPermissionLevel = EAdminPermissionLevel.BonusSupport,
            Comment = "My Long Comment"
        };

        //act
        var result = await _ongoingBonusAllocationProcessor.TryAllocateOngoingBonusAsync(createOngoingBonusAllocationRequest, CancellationToken.None);

        //assert
        Assert.IsFalse(result.IsSuccess);
        Assert.IsNull(result.SelectedBonusConfiguration);
        Assert.IsNull(result.EligibleBonusType);
        Assert.AreEqual(expectedErrorMessagePrefix + expectedErrorMessage, result.ErrorMessage);
        Assert.AreEqual(EGeneralErrorType.ValidationError, result.ErrorType);
    }
    
    [TestMethod]
    public async Task TryAllocateTwoOngoingBonusAsync_HappyFlow()
    {
        //arrange
        var firstBonusConfiguration = new BonusConfiguration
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
        
        _configurationServiceMock
            .Setup(mock => mock.GetFilteredAsync(
                It.IsAny<GetBonusConfigurationsFilteredRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([firstBonusConfiguration]);
        _ongoingBonusAllocationValidatorMock
            .Setup(mock => mock.CanAllocateOngoingBonus(
                It.IsAny<BonusConfiguration>(),
                It.IsAny<long>(),
                It.IsAny<decimal>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CanAllocateOngoingBonusResult()
            {
                IsSuccess = true
            });

        var createOngoingFirstBonusAllocationRequest = new CreateOngoingBonusAllocationRequest()
        {
            UserRoleId = 12,
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusConfigurationId = 1,
            AdminPermissionLevel = EAdminPermissionLevel.BonusSupport,
            Comment = "My Long Comment"
        };

        //act
        var result1 = await _ongoingBonusAllocationProcessor.TryAllocateOngoingBonusAsync(createOngoingFirstBonusAllocationRequest, CancellationToken.None);
        
        //assert
        Assert.IsTrue(result1.IsSuccess);
        Assert.AreEqual(firstBonusConfiguration, result1.SelectedBonusConfiguration);
        Assert.IsNull(result1.EligibleBonusType);
        
        //arrange
        var secondBonusConfiguration = new BonusConfiguration
        {
            Name = "n",
            BonusConfigurationId = 2,
            Revision = 2,
            BonusAmountInUsd = 1,
            EventType = EBonusEventType.OngoingBonus,
            IsEnabled = true,
            TimeToLiveDays = 10,
            BonusType = EBonusType.CommissionCredit,
            SupportAgentMaxPercentage = 15,
            SupportManagerMaxPercentage = 30,
            MaxBonusCountPerUser = 2
        };
        _configurationServiceMock.Setup(mock => mock.GetFilteredAsync(
                It.IsAny<GetBonusConfigurationsFilteredRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([secondBonusConfiguration]);
        
        var createOngoingSecondBonusAllocationRequest = new CreateOngoingBonusAllocationRequest()
        {
            UserRoleId = 12,
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusConfigurationId = 2,
            AdminPermissionLevel = EAdminPermissionLevel.BonusSupport,
            Comment = "My Long Comment"
        };
        
        // act
        var result2 = await _ongoingBonusAllocationProcessor.TryAllocateOngoingBonusAsync(createOngoingSecondBonusAllocationRequest, CancellationToken.None);
        
        // assert
        Assert.IsTrue(result2.IsSuccess);
        Assert.AreEqual(secondBonusConfiguration, result2.SelectedBonusConfiguration);
        Assert.IsNull(result2.EligibleBonusType);
    }
   
    [TestMethod]
    public async Task TryAllocateOngoingBonusAsync_NullSupportMaxPercentage_CanAllocateGetsNull()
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
            SupportAgentMaxPercentage = null,
            SupportManagerMaxPercentage = null,
            MaxBonusCountPerUser = 6
        };
        _configurationServiceMock
            .Setup(mock => mock.GetFilteredAsync(
                It.IsAny<GetBonusConfigurationsFilteredRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([configuration]);
        
        _ongoingBonusAllocationValidatorMock
            .Setup(mock => mock.CanAllocateOngoingBonus(
                It.IsAny<BonusConfiguration>(),
                It.IsAny<long>(),
                It.IsAny<decimal?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CanAllocateOngoingBonusResult()
            {
                IsSuccess = true
            });
        
        var createOngoingBonusAllocationRequest = new CreateOngoingBonusAllocationRequest()
        {
            UserRoleId = 12,
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusConfigurationId = 1,
            AdminPermissionLevel = EAdminPermissionLevel.BonusSupport,
            Comment = "My Long Comment"
        };
        
        //act
        await _ongoingBonusAllocationProcessor.TryAllocateOngoingBonusAsync(createOngoingBonusAllocationRequest, CancellationToken.None);
        
        //assert
        _ongoingBonusAllocationValidatorMock.Verify(
            mock => mock.CanAllocateOngoingBonus(
                It.IsAny<BonusConfiguration>(),
                It.IsAny<long>(),
                It.Is<decimal?>(maxAllowedPercentage => maxAllowedPercentage == null),
                It.IsAny<CancellationToken>()),
            Times.Once,
            "CanAllocate should have been called with maxAllowedPercentage as null."
        );
    }
}