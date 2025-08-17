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
public class InitialDepositBonusAllocationProcessorTests
{
    private InitialDepositBonusAllocationProcessor _initialDepositBonusAllocationProcessor = null!;
    private Mock<IBonusConfigurationService> _configurationServiceMock = null!; //
    private Mock<IBonusAllocationHedge> _bonusAllocationHedgeMock = null!; //

    [TestInitialize]
    public void Initialize()
    {
        _configurationServiceMock = new Mock<IBonusConfigurationService>(); 
        _bonusAllocationHedgeMock = new Mock<IBonusAllocationHedge>(); 

        _initialDepositBonusAllocationProcessor = new InitialDepositBonusAllocationProcessor(
            _configurationServiceMock.Object,
            _bonusAllocationHedgeMock.Object, 
            NullLogger<InitialDepositBonusAllocationProcessor>.Instance);
    }
    
    [TestMethod]
    public async Task TryAllocateInitialDepositBonusAsync_DepositIsAboveRequirement()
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
        _bonusAllocationHedgeMock.Setup(mock =>
                mock.CanAllocateBonus(
                    It.IsAny<EBonusType>(),
                    It.IsAny<long>(),
                    It.IsAny<decimal>()))
            .Returns(true);
        _configurationServiceMock.Setup(mock =>
                mock.GetEligibleAsync(
                    It.IsAny<bool>(),
                    It.IsAny<EProductType>(),
                    It.IsAny<ERegulationType>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration>
            {
                configuration
            });

        var createDepositBasedAllocationRequest = new CreateDepositBasedAllocationRequest
        {
            UserRoleId = 12,
            ProductType = EProductType.Futures,
            DepositAmountInUserCurrency = 100,
            PreFirstDeposit = true,
            RegulationType = ERegulationType.CFTC
        };

        //act
        var result = await _initialDepositBonusAllocationProcessor.TryAllocateInitialDepositBonusAsync(createDepositBasedAllocationRequest, CancellationToken.None);

        //assert
        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(configuration, result.SelectedBonusConfiguration);
        Assert.IsFalse(result.EligibleBonusType!.Count != 0);
    }
    
    [TestMethod]
    public async Task TryAllocateInitialDepositBonusAsync_DepositIsBelowRequirement()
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
            MinDepositAmountInUsd = 1000,
            TimeToLiveDays = 10,
            BonusType = EBonusType.CommissionCredit
        };
        _bonusAllocationHedgeMock.Setup(mock =>
                mock.CanAllocateBonus(
                    It.IsAny<EBonusType>(),
                    It.IsAny<long>(),
                    It.IsAny<decimal>()))
            .Returns(true);
        _configurationServiceMock.Setup(mock =>
                mock.GetEligibleAsync(
                    It.IsAny<bool>(),
                    It.IsAny<EProductType>(),
                    It.IsAny<ERegulationType>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration>
            {
                configuration
            });
        var createDepositBasedAllocationRequest = new CreateDepositBasedAllocationRequest
        {
            UserRoleId = 1,
            ProductType = EProductType.Futures,
            DepositAmountInUserCurrency = 100,
            PreFirstDeposit = true,
            RegulationType = ERegulationType.CFTC
        };

        //act
        var result = await _initialDepositBonusAllocationProcessor.TryAllocateInitialDepositBonusAsync(createDepositBasedAllocationRequest, CancellationToken.None);

        //assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual("No eligible bonus found.", result.ErrorMessage);
        Assert.AreEqual(EGeneralErrorType.ValidationError, result.ErrorType);
    }
    
    [TestMethod]
    public async Task TryAllocateInitialDepositBonusAsync_ChooseHighestDepositBonus()
    {
        //arrange
        var configurationLow = new BonusConfiguration
        {
            Name = "n",
            BonusConfigurationId = 1,
            Revision = 1,
            BonusAmountInUsd = 100,
            EventType = EBonusEventType.InitialDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 1000,
            TimeToLiveDays = 10,
            BonusType = EBonusType.CommissionCredit
        };
        var configurationHigh = new BonusConfiguration
        {
            Name = "n",
            BonusConfigurationId = 2,
            Revision = 1,
            BonusAmountInUsd = 1000,
            EventType = EBonusEventType.InitialDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 10000,
            TimeToLiveDays = 10,
            BonusType = EBonusType.CommissionCredit
        };
        _bonusAllocationHedgeMock.Setup(mock =>
                mock.CanAllocateBonus(
                    It.IsAny<EBonusType>(),
                    It.IsAny<long>(),
                    It.IsAny<decimal>()))
            .Returns(true);
        _configurationServiceMock.Setup(mock =>
                mock.GetEligibleAsync(
                    It.IsAny<bool>(),
                    It.IsAny<EProductType>(),
                    It.IsAny<ERegulationType>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration>
            {
                configurationLow,
                configurationHigh
            });
        var createDepositBasedAllocationRequest = new CreateDepositBasedAllocationRequest
        {
            UserRoleId = 1,
            ProductType = EProductType.Futures,
            DepositAmountInUserCurrency = configurationHigh.MinDepositAmountInUsd.Value,
            PreFirstDeposit = true
        };

        //act
        var result = await _initialDepositBonusAllocationProcessor.TryAllocateInitialDepositBonusAsync(createDepositBasedAllocationRequest, CancellationToken.None);

        //assert
        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(configurationHigh, result.SelectedBonusConfiguration);
        Assert.IsTrue(result.EligibleBonusType?.Count == 0);
    }
    
    [TestMethod]
    public async Task TryAllocateInitialDepositBonusAsync_UpdateEligibleBonuses()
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
        _bonusAllocationHedgeMock.Setup(mock =>
                mock.CanAllocateBonus(
                    It.IsAny<EBonusType>(),
                    It.IsAny<long>(),
                    It.IsAny<decimal>()))
            .Returns(true);
        _configurationServiceMock.Setup(mock =>
                mock.GetEligibleAsync(
                    It.IsAny<bool>(),
                    It.IsAny<EProductType>(),
                    It.IsAny<ERegulationType>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration>
            {
                configuration
            });

        var createDepositBasedAllocationRequest = new CreateDepositBasedAllocationRequest
        {
            UserRoleId = 12,
            ProductType = EProductType.Futures,
            PreFirstDeposit = true,
            DepositAmountInUserCurrency = 1000
        };

        //act
        var result = await _initialDepositBonusAllocationProcessor.TryAllocateInitialDepositBonusAsync(createDepositBasedAllocationRequest,CancellationToken.None);

        //assert
        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(configuration, result.SelectedBonusConfiguration);
        Assert.IsTrue(result.EligibleBonusType?.Count == 0);
    }
    
    [TestMethod]
    public async Task TryAllocateInitialDepositBonusAsync_HedgeBlock()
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
        _bonusAllocationHedgeMock.Setup(mock =>
                mock.CanAllocateBonus(
                    It.IsAny<EBonusType>(),
                    It.IsAny<long>(),
                    It.IsAny<decimal>()))
            .Returns(false);
        _configurationServiceMock.Setup(mock =>
                mock.GetEligibleAsync(
                    It.IsAny<bool>(),
                    It.IsAny<EProductType>(),
                    It.IsAny<ERegulationType>(),
                    It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration>
            {
                configuration
            });

        var createDepositBasedAllocationRequest = new CreateDepositBasedAllocationRequest
        {
            UserRoleId = 12,
            ProductType = EProductType.Futures,
            DepositAmountInUserCurrency = 100,
            PreFirstDeposit = true,
            RegulationType = ERegulationType.CFTC
        };

        //act
        var result = await _initialDepositBonusAllocationProcessor.TryAllocateInitialDepositBonusAsync(createDepositBasedAllocationRequest, CancellationToken.None);

        //assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual("Couldn't allocate bonus - hedge", result.ErrorMessage);
        Assert.AreEqual(EGeneralErrorType.ValidationError, result.ErrorType);
    }
}