using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Services;
using IVS.BonusServices.BonusService.Repositories;
using IVS.BonusServices.BonusService.Model.Configuration;
using IVS.Enums;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace IVS.BonusService.Tests.Services;

[TestClass]
public class BonusConfigurationRequestValidatorTests
{
    private IBonusConfigurationRequestValidator _bonusConfigurationRequestValidator = null!;
    private Mock<IBonusConfigurationRepository> _bonusConfigurationRepositoryMock = null!;
    
    [TestInitialize]
    public void Initialize()
    {
        _bonusConfigurationRepositoryMock = new Mock<IBonusConfigurationRepository>();
        _bonusConfigurationRequestValidator = new BonusConfigurationRequestValidator(_bonusConfigurationRepositoryMock.Object);
    }
    
    [TestMethod]
    public async Task IsValidRequest_GoodInitialDeposit_Pass()
    {
        // Arrange
        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusConfigurationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration>());
        
        var request = new BonusConfigurationValidationParams
        {
            Name = "Test",
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusAmountInUsd = 100,
            MaxAllocationAmountInUsd = 1000,
            BonusType = EBonusType.CommissionCredit,
            EventType = EBonusEventType.InitialDeposit,
            MinDepositAmountInUsd = 100,
            TimeToLiveDays = 10
        };
        
        // Act
        var (isValid, errorMessage) = await _bonusConfigurationRequestValidator.IsValidRequestAsync(request, CancellationToken.None);
        
        // Assert
        Assert.IsTrue(isValid);
        Assert.IsNull(errorMessage);
    }
    
    [TestMethod]
    public async Task IsValidRequest_GoodOngoingBonus_Pass()
    {
        // Arrange
        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusConfigurationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration>());
        
        var request = new BonusConfigurationValidationParams
        {
            Name = "Ongoing Bonus",
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusAmountInUsd = 150,
            BonusType = EBonusType.CommissionCredit,
            EventType = EBonusEventType.OngoingBonus,
            SupportAgentMaxPercentage = 20,
            SupportManagerMaxPercentage = 50,
            TimeToLiveDays = 30
        };

        // Act
        var (isValid, errorMessage) = await _bonusConfigurationRequestValidator.IsValidRequestAsync(request, CancellationToken.None);

        // Assert
        Assert.IsTrue(isValid);
        Assert.IsNull(errorMessage);
    }
    
    [TestMethod]
    public async Task IsValidRequest_GoodInviteAFriendCommissionCreditBonus_Pass()
    {
        // Arrange
        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusConfigurationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration>());
        
        var request = new BonusConfigurationValidationParams
        {
            Name = "Ongoing Bonus",
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusAmountInUsd = 150,
            BonusType = EBonusType.CommissionCredit,
            EventType = EBonusEventType.InviteAFriend,
            SupportAgentMaxPercentage = 20,
            SupportManagerMaxPercentage = 50,
            TimeToLiveDays = 30
        };

        // Act
        var (isValid, errorMessage) = await _bonusConfigurationRequestValidator.IsValidRequestAsync(request, CancellationToken.None);

        // Assert
        Assert.IsTrue(isValid);
        Assert.IsNull(errorMessage);
    }
    
    [TestMethod]
    public async Task IsValidRequest_GoodCashBonus_Pass()
    {
        // Arrange
        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusConfigurationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration>());
        
        var request = new BonusConfigurationValidationParams
        {
            Name = "Cash Bonus",
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusAmountInUsd = 200,
            BonusType = EBonusType.Cash,
            EventType = EBonusEventType.InviteAFriend,
            MaxBonusCountPerUser = 1
        };

        // Act
        var (isValid, errorMessage) = await _bonusConfigurationRequestValidator.IsValidRequestAsync(request, CancellationToken.None);

        // Assert
        Assert.IsTrue(isValid);
        Assert.IsNull(errorMessage);
    }
    
    [TestMethod]
    public async Task IsValidRequest_CashBonusAbove1000_Fails()
    {
        // Arrange
        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusConfigurationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration>());
        
        var request = new BonusConfigurationValidationParams
        {
            Name = "Cash Bonus",
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusAmountInUsd = 1001,
            BonusType = EBonusType.Cash,
            EventType = EBonusEventType.InviteAFriend,
            MaxBonusCountPerUser = 1
        };

        // Act
        var (isValid, errorMessage) = await _bonusConfigurationRequestValidator.IsValidRequestAsync(request, CancellationToken.None);

        // Assert
        Assert.IsFalse(isValid);
        Assert.AreEqual("bonusAmountInUsd: 1001 must be less than or equal to 1000$ with InviteAFriend event", errorMessage);
    }
    
    [TestMethod]
    public async Task IsValidRequest_CashBonusCountAbove2_Fails()
    {
        // Arrange
        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusConfigurationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration>());
        
        var request = new BonusConfigurationValidationParams
        {
            Name = "Cash Bonus",
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusAmountInUsd = 200,
            BonusType = EBonusType.Cash,
            EventType = EBonusEventType.InviteAFriend,
            MaxBonusCountPerUser = 3
        };

        // Act
        var (isValid, errorMessage) = await _bonusConfigurationRequestValidator.IsValidRequestAsync(request, CancellationToken.None);

        // Assert
        Assert.IsFalse(isValid);
        Assert.AreEqual("maxBonusCountPerUser: 3 must be less than or equal to 2 with InviteAFriend event", errorMessage);
    }
    
    [TestMethod]
    public async Task IsValidRequest_MissingName_Fail()
    {
        // Arrange
        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusConfigurationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration>());
        
        var request = new BonusConfigurationValidationParams
        {
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusAmountInUsd = 100,
            MaxAllocationAmountInUsd = 1000,
            BonusType = EBonusType.CommissionCredit,
            EventType = EBonusEventType.InitialDeposit,
            MinDepositAmountInUsd = 100,
            TimeToLiveDays = 10
        };

        // Act
        var (isValid, errorMessage) = await _bonusConfigurationRequestValidator.IsValidRequestAsync(request, CancellationToken.None);

        // Assert
        Assert.IsFalse(isValid);
        Assert.AreEqual("name must contains value", errorMessage);
    }
    
    [TestMethod]
    public async Task IsValidRequest_InvalidRegulationType_Fail()
    {
        // Arrange
        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusConfigurationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration>());
        
        var request = new BonusConfigurationValidationParams
        {
            Name = "Test",
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.FCA, // Not supported
            BonusAmountInUsd = 100,
            MaxAllocationAmountInUsd = 1000,
            BonusType = EBonusType.CommissionCredit,
            EventType = EBonusEventType.InitialDeposit,
            MinDepositAmountInUsd = 100,
            TimeToLiveDays = 10
        };

        // Act
        var (isValid, errorMessage) = await _bonusConfigurationRequestValidator.IsValidRequestAsync(request, CancellationToken.None);

        // Assert
        Assert.IsFalse(isValid);
        Assert.AreEqual("FCA: FCA not supported", errorMessage);
    }
    
    [TestMethod]
    public async Task IsValidRequest_NegativeBonusAmount_Fail()
    {
        // Arrange
        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusConfigurationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration>());
        
        var request = new BonusConfigurationValidationParams
        {
            Name = "Test",
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusAmountInUsd = -50, // Invalid
            MaxAllocationAmountInUsd = 1000,
            BonusType = EBonusType.CommissionCredit,
            EventType = EBonusEventType.InitialDeposit,
            MinDepositAmountInUsd = 100,
            TimeToLiveDays = 10
        };

        // Act
        var (isValid, errorMessage) = await _bonusConfigurationRequestValidator.IsValidRequestAsync(request, CancellationToken.None);

        // Assert
        Assert.IsFalse(isValid);
        Assert.AreEqual("bonusAmountInUsd: -50 must be positive", errorMessage);
    }
    
    [TestMethod]
    public async Task IsValidRequest_OngoingBonus_InvalidSupportAgentPercentage_Fail()
    {
        // Arrange
        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusConfigurationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration>());
        
        var request = new BonusConfigurationValidationParams
        {
            Name = "Test",
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusAmountInUsd = 100,
            BonusType = EBonusType.CommissionCredit,
            EventType = EBonusEventType.OngoingBonus,
            SupportAgentMaxPercentage = 120, // Invalid
            SupportManagerMaxPercentage = 50,
            TimeToLiveDays = 10
        };

        // Act
        var (isValid, errorMessage) = await _bonusConfigurationRequestValidator.IsValidRequestAsync(request, CancellationToken.None);

        // Assert
        Assert.IsFalse(isValid);
        Assert.AreEqual("supportAgentMaxPercentage: 120 must be between 0 and 100", errorMessage);
    }
    
    [TestMethod]
    public async Task IsValidRequest_InviteAFriendCommissionCredit_InvalidSupportAgentPercentage_Fail()
    {
        // Arrange
        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusConfigurationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration>());
        
        var request = new BonusConfigurationValidationParams
        {
            Name = "Test",
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusAmountInUsd = 100,
            BonusType = EBonusType.CommissionCredit,
            EventType = EBonusEventType.InviteAFriend,
            SupportAgentMaxPercentage = 120, // Invalid
            SupportManagerMaxPercentage = 50,
            TimeToLiveDays = 10
        };

        // Act
        var (isValid, errorMessage) = await _bonusConfigurationRequestValidator.IsValidRequestAsync(request, CancellationToken.None);

        // Assert
        Assert.IsFalse(isValid);
        Assert.AreEqual("supportAgentMaxPercentage: 120 must be between 0 and 100", errorMessage);
    }
    
    [TestMethod]
    public async Task IsValidRequest_OngoingBonus_SupportPercentagesBothNull_Pass()
    {
        // Arrange
        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusConfigurationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration>());
        
        var request = new BonusConfigurationValidationParams
        {
            Name = "Test",
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusAmountInUsd = 100,
            BonusType = EBonusType.CommissionCredit,
            EventType = EBonusEventType.OngoingBonus,
            SupportAgentMaxPercentage = null, 
            SupportManagerMaxPercentage = null,
            TimeToLiveDays = 10
        };

        // Act
        var (isValid, _) = await _bonusConfigurationRequestValidator.IsValidRequestAsync(request, CancellationToken.None);

        // Assert
        Assert.IsTrue(isValid);
    }
    
    [TestMethod]
    public async Task IsValidRequest_InviteAFriend_SupportPercentagesBothNull_Pass()
    {
        // Arrange
        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusConfigurationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration>());
        
        var request = new BonusConfigurationValidationParams
        {
            Name = "Test",
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusAmountInUsd = 100,
            BonusType = EBonusType.CommissionCredit,
            EventType = EBonusEventType.InviteAFriend,
            SupportAgentMaxPercentage = null, 
            SupportManagerMaxPercentage = null,
            TimeToLiveDays = 10
        };

        // Act
        var (isValid, _) = await _bonusConfigurationRequestValidator.IsValidRequestAsync(request, CancellationToken.None);

        // Assert
        Assert.IsTrue(isValid);
    }
    
    [TestMethod]
    public async Task IsValidRequest_OngoingBonusEventAndCashType_Fail()
    {
        // Arrange
        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusConfigurationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration>());
        
        var request = new BonusConfigurationValidationParams
        {
            Name = "Ongoing Bonus with Cash",
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusAmountInUsd = 200,
            BonusType = EBonusType.Cash, // Invalid for Ongoing Bonus
            EventType = EBonusEventType.OngoingBonus,
            SupportAgentMaxPercentage = 20,
            SupportManagerMaxPercentage = 50,
            TimeToLiveDays = 30
        };

        // Act
        var (isValid, errorMessage) = await _bonusConfigurationRequestValidator.IsValidRequestAsync(request, CancellationToken.None);

        // Assert
        Assert.IsFalse(isValid);
        Assert.AreEqual("Bonus Type ,Cash, is not valid for the selected Event Type, OngoingBonus", errorMessage);
    }
}