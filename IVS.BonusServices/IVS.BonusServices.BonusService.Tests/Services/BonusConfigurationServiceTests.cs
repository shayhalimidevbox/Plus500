using AutoMapper;
using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Configuration;
using IVS.BonusServices.BonusService.Model.Configuration;
using IVS.BonusServices.BonusService.Repositories;
using IVS.BonusServices.BonusService.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace IVS.BonusService.Tests.Services;

[TestClass]
public class BonusConfigurationServiceTests
{
    private readonly Mapper _mapper;
    private BonusConfigurationService _bonusConfigurationService = null!;
    private Mock<IBonusConfigurationRepository> _bonusConfigurationRepositoryMock = null!;
    private Mock<IBonusConfigurationRequestValidator> _requestValidatorMock = null!;
    private Mock<IEventsPublisher> _eventsPublisher = null!;

    public BonusConfigurationServiceTests()
    {
        _mapper = new Mapper(new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>()));

    }

    [TestInitialize]
    public void Initialize()
    {
        _bonusConfigurationRepositoryMock = new Mock<IBonusConfigurationRepository>();
        _requestValidatorMock = new Mock<IBonusConfigurationRequestValidator>();
        _eventsPublisher = new Mock<IEventsPublisher>();
        _bonusConfigurationService = new BonusConfigurationService(_mapper, _bonusConfigurationRepositoryMock.Object, _requestValidatorMock.Object, _eventsPublisher.Object);
    }

    [TestMethod]
    public async Task CreateAsync_CommissionCredit_HappyPath()
    {
        //arrange
        _requestValidatorMock.Setup(mock => mock.IsValidRequestAsync(It.IsAny<BonusConfigurationValidationParams>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((true, null));
        var maxId = 2u;
        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetMaxBonusConfigurationIdAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(maxId);
        var request = new CreateBonusConfigurationRequest()
        {
            Name = "n",
            BonusAmountInUsd = 1,
            EventType = EBonusEventType.InitialDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 2,
            TimeToLiveDays = 10,
            BonusType = EBonusType.CommissionCredit
        };
        //act
        var result = await _bonusConfigurationService.CreateAsync(request, CancellationToken.None);

        //assert
        Assert.IsNotNull(result);
        Assert.AreEqual(request.Name, result.Output!.Name);
        Assert.AreEqual(request.BonusAmountInUsd, result.Output.BonusAmountInUsd);
        Assert.AreEqual(request.EventType, result.Output.EventType);
        Assert.AreEqual(request.IsEnabled, result.Output.IsEnabled);
        Assert.AreEqual(request.MinDepositAmountInUsd, result.Output.MinDepositAmountInUsd);
        Assert.AreEqual(request.TimeToLiveDays, result.Output.TimeToLiveDays);
        Assert.AreEqual(request.BonusType, result.Output.BonusType);
        Assert.AreEqual(maxId + 1, result.Output.BonusConfigurationId);
        Assert.AreEqual(0u, result.Output.Revision);
    }

    [TestMethod]
    public async Task CreateAsync_Cash_HappyPath()
    {
        //arrange
        _requestValidatorMock.Setup(mock => mock.IsValidRequestAsync(It.IsAny<BonusConfigurationValidationParams>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((true, null));
        var maxId = 2u;
        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetMaxBonusConfigurationIdAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(maxId);
        var request = new CreateBonusConfigurationRequest()
        {
            Name = "n",
            BonusAmountInUsd = 1,
            EventType = EBonusEventType.InviteAFriend,
            IsEnabled = true,
            BonusType = EBonusType.Cash
        };
        //act
        var result = await _bonusConfigurationService.CreateAsync(request, CancellationToken.None);

        //assert
        Assert.IsNotNull(result);
        Assert.AreEqual(request.Name, result.Output!.Name);
        Assert.AreEqual(request.BonusAmountInUsd, result.Output.BonusAmountInUsd);
        Assert.AreEqual(request.EventType, result.Output.EventType);
        Assert.AreEqual(request.IsEnabled, result.Output.IsEnabled);
        Assert.AreEqual(request.MinDepositAmountInUsd, result.Output.MinDepositAmountInUsd);
        Assert.AreEqual(request.TimeToLiveDays, result.Output.TimeToLiveDays);
        Assert.AreEqual(request.BonusType, result.Output.BonusType);
        Assert.AreEqual(maxId + 1, result.Output.BonusConfigurationId);
        Assert.AreEqual(0u, result.Output.Revision);
    }

    [TestMethod]
    public async Task CreateAsync_ValidationFail()
    {
        //arrange
        var errorMessage = "errorMessage";
        _requestValidatorMock.Setup(mock => mock.IsValidRequestAsync(It.IsAny<BonusConfigurationValidationParams>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((false, errorMessage));
        //act
        var result = await _bonusConfigurationService.CreateAsync(new CreateBonusConfigurationRequest(), CancellationToken.None);

        //assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(errorMessage, result.ErrorMessage);
    }
    
    


    [TestMethod]
    public async Task UpdateAsync_CommissionCredit_HappyPath()
    {
        //arrange
        _requestValidatorMock.Setup(mock => mock.IsValidRequestAsync(It.IsAny<BonusConfigurationValidationParams>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((true, null));
        var existBonusConfiguration = new BonusConfiguration()
        {
            BonusConfigurationId = 1,
            Revision = 0
        };
        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetByIdAsync(existBonusConfiguration.BonusConfigurationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existBonusConfiguration);
        var request = new UpdateBonusConfigurationRequest()
        {
            Name = "n",
            BonusConfigurationId = existBonusConfiguration.BonusConfigurationId,
            CurrentRevision = existBonusConfiguration.Revision,
            BonusAmountInUsd = 1,
            EventType = EBonusEventType.InitialDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 2,
            TimeToLiveDays = 10,
            BonusType = EBonusType.CommissionCredit
        };
        //act
        var result = await _bonusConfigurationService.UpdateAsync(request, CancellationToken.None);

        //assert
        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(request.Name, result.Output!.Name);
        Assert.AreEqual(request.BonusAmountInUsd, result.Output.BonusAmountInUsd);
        Assert.AreEqual(request.EventType, result.Output.EventType);
        Assert.AreEqual(request.IsEnabled, result.Output.IsEnabled);
        Assert.AreEqual(request.MinDepositAmountInUsd, result.Output.MinDepositAmountInUsd);
        Assert.AreEqual(request.TimeToLiveDays, result.Output.TimeToLiveDays);
        Assert.AreEqual(request.BonusType, result.Output.BonusType);
        Assert.AreEqual(request.BonusConfigurationId, result.Output.BonusConfigurationId);
        Assert.AreEqual(request.CurrentRevision + 1u, result.Output.Revision);
    }
    
    [TestMethod]
    public async Task UpdateAsync_Cash_HappyPath()
    {
        //arrange
        _requestValidatorMock.Setup(mock => mock.IsValidRequestAsync(It.IsAny<BonusConfigurationValidationParams>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((true, null));
        var existBonusConfiguration = new BonusConfiguration()
        {
            BonusConfigurationId = 1,
            Revision = 0,
            BonusType = EBonusType.Cash,
            EventType = EBonusEventType.InviteAFriend
        };
        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetByIdAsync(existBonusConfiguration.BonusConfigurationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existBonusConfiguration);
        var request = new UpdateBonusConfigurationRequest()
        {
            Name = "n",
            BonusConfigurationId = existBonusConfiguration.BonusConfigurationId,
            CurrentRevision = existBonusConfiguration.Revision,
            BonusAmountInUsd = 1,
            EventType = EBonusEventType.InviteAFriend,
            IsEnabled = true,
            BonusType = EBonusType.Cash
        };
        //act
        var result = await _bonusConfigurationService.UpdateAsync(request, CancellationToken.None);

        //assert
        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(request.Name, result.Output!.Name);
        Assert.AreEqual(request.BonusAmountInUsd, result.Output.BonusAmountInUsd);
        Assert.AreEqual(request.EventType, result.Output.EventType);
        Assert.AreEqual(request.IsEnabled, result.Output.IsEnabled);
        Assert.AreEqual(request.MinDepositAmountInUsd, result.Output.MinDepositAmountInUsd);
        Assert.AreEqual(request.TimeToLiveDays, result.Output.TimeToLiveDays);
        Assert.AreEqual(request.BonusType, result.Output.BonusType);
        Assert.AreEqual(request.BonusConfigurationId, result.Output.BonusConfigurationId);
        Assert.AreEqual(request.CurrentRevision + 1u, result.Output.Revision);
    }

    [TestMethod]
    public async Task UpdateAsync_ValidationFail()
    {
        //arrange
        var errorMessage = "errorMessage";
        _requestValidatorMock.Setup(mock => mock.IsValidRequestAsync(It.IsAny<BonusConfigurationValidationParams>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((false, errorMessage));
        //act
        var result = await _bonusConfigurationService.UpdateAsync(new UpdateBonusConfigurationRequest(), CancellationToken.None);

        //assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(errorMessage, result.ErrorMessage);
    }


    [TestMethod]
    public async Task UpdateAsync_ConcurrencyFail()
    {
        //arrange
        _requestValidatorMock.Setup(mock => mock.IsValidRequestAsync(It.IsAny<BonusConfigurationValidationParams>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((true, null));
        var existBonusConfiguration = new BonusConfiguration()
        {
            BonusConfigurationId = 1,
            Revision = 1
        };
        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetByIdAsync(existBonusConfiguration.BonusConfigurationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existBonusConfiguration);
        var request = new UpdateBonusConfigurationRequest()
        {
            Name = "n",
            BonusConfigurationId = existBonusConfiguration.BonusConfigurationId,
            CurrentRevision = existBonusConfiguration.Revision - 1,
            BonusAmountInUsd = 1,
            EventType = EBonusEventType.InitialDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 2,
            TimeToLiveDays = 10,
            BonusType = EBonusType.CommissionCredit
        };
        //act
        var result = await _bonusConfigurationService.UpdateAsync(request, CancellationToken.None);

        //assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(EUpdateBonusConfigurationErrorType.ConcurrencyError, result.ErrorType);
    }

    [TestMethod]
    public async Task UpdateAsync_NotFoundFail()
    {
        //arrange
        _requestValidatorMock.Setup(mock => mock.IsValidRequestAsync(It.IsAny<BonusConfigurationValidationParams>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((true, null));
        var existBonusConfiguration = new BonusConfiguration()
        {
            BonusConfigurationId = 1,
            Revision = 1
        };
        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetByIdAsync(existBonusConfiguration.BonusConfigurationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((BonusConfiguration?) null);
        var request = new UpdateBonusConfigurationRequest()
        {
            Name = "n",
            BonusConfigurationId = existBonusConfiguration.BonusConfigurationId,
            CurrentRevision = existBonusConfiguration.Revision,
            BonusAmountInUsd = 1,
            EventType = EBonusEventType.InitialDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 2,
            TimeToLiveDays = 10,
            BonusType = EBonusType.CommissionCredit
        };
        //act
        var result = await _bonusConfigurationService.UpdateAsync(request, CancellationToken.None);

        //assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(EUpdateBonusConfigurationErrorType.NotFound, result.ErrorType);
    }
}