using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.BonusServices.BonusService.Model.Configuration;
using IVS.BonusServices.BonusService.Repositories;
using IVS.BonusServices.BonusService.Services;
using IVS.Enums;
using IVS.FuturesTradingServices.Enums;
using IVS.Web.CashierService.Client;
using IVS.Web.CashierService.Client.Dto;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using EBonusEventType = IVS.BonusServices.BonusService.Client.Enums.EBonusEventType;
using EBonusType = IVS.BonusServices.BonusService.Client.Enums.EBonusType;

namespace IVS.BonusService.Tests.Services;

[TestClass]
public class CashBonusAllocationProcessorTests
{
    private CashBonusAllocationProcessor _cashBonusAllocationProcessor = null!;
    private Mock<IBonusConfigurationService> _configurationServiceMock = null!; 
    private Mock<IBonusAllocationRepository> _bonusAllocationRepositoryMock = null!; 
    private Mock<ICashierServiceClient> _cashierServiceClient = null!; 

    [TestInitialize]
    public void Initialize()
    {
        _configurationServiceMock = new Mock<IBonusConfigurationService>(); 
        _bonusAllocationRepositoryMock = new Mock<IBonusAllocationRepository>(); 
        _cashierServiceClient = new Mock<ICashierServiceClient>(); 

        _cashBonusAllocationProcessor = new CashBonusAllocationProcessor(
            _configurationServiceMock.Object,
            _bonusAllocationRepositoryMock.Object,
            _cashierServiceClient.Object,
            NullLogger<CashBonusAllocationProcessor>.Instance);
    }
    
    [TestMethod]
    public async Task TryAllocateCashBonusAsync_HappyFlow()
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
            BonusType = EBonusType.Cash,
            MaxBonusCountPerUser = 6
        };
        _configurationServiceMock
            .Setup(mock => mock.GetFilteredAsync(
                It.IsAny<GetBonusConfigurationsFilteredRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([configuration]);
        
        _bonusAllocationRepositoryMock
            .Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusAllocationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult { Records = [] });

        var createCashBonusAllocationRequest = new CreateCashBonusAllocationRequest()
        {
            UserRoleId = 12,
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusConfigurationId = 1,
            AssignedByAdminId = 188,
            Comment = "My Long Comment",
            AdminPermissionLevel = EAdminPermissionLevel.BonusConfigurationAdmin
        };
        
        _cashierServiceClient.Setup(mock => mock.UserEvents
                .GetFilteredAsync(It.IsAny<int>(), It.IsAny<EUserProductEventType[]>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserEventsResponseApi
            {
                IsSuccess = true,
                Data = [new UserEventApi()]
            });

        //act
        var result = await _cashBonusAllocationProcessor.TryAllocateCashBonusAsync(createCashBonusAllocationRequest, CancellationToken.None);

        //assert
        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(configuration, result.SelectedBonusConfiguration);
        Assert.IsNull(result.EligibleBonusType);
    }
    
    [TestMethod]
    public async Task TryAllocateCashBonusAsync_CashierServiceNoConnection_Fails()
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
            BonusType = EBonusType.Cash,
            MaxBonusCountPerUser = 6
        };
        _configurationServiceMock
            .Setup(mock => mock.GetFilteredAsync(
                It.IsAny<GetBonusConfigurationsFilteredRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([configuration]);
        
        _bonusAllocationRepositoryMock
            .Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusAllocationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult { Records = [] });

        var createCashBonusAllocationRequest = new CreateCashBonusAllocationRequest()
        {
            UserRoleId = 12,
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusConfigurationId = 1,
            AssignedByAdminId = 188,
            Comment = "My Long Comment",
            AdminPermissionLevel = EAdminPermissionLevel.BonusConfigurationAdmin
        };

        _cashierServiceClient.Setup(mock => mock.UserEvents
                .GetFilteredAsync(It.IsAny<int>(), It.IsAny<EUserProductEventType[]>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserEventsResponseApi
            {
                IsSuccess = false,
                ErrorMessage = "No Connection"
            });

        //act
        var result = await _cashBonusAllocationProcessor.TryAllocateCashBonusAsync(createCashBonusAllocationRequest, CancellationToken.None);

        //assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(result.ErrorMessage, "Cash bonus not allocated - UserEvents.GetFilteredAsync failed. Error: No Connection");;
    }
    
    [TestMethod]
    public async Task TryAllocateCashBonusAsync_NoFirstDeposit_Fails()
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
            BonusType = EBonusType.Cash,
            MaxBonusCountPerUser = 6
        };
        _configurationServiceMock
            .Setup(mock => mock.GetFilteredAsync(
                It.IsAny<GetBonusConfigurationsFilteredRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([configuration]);
        
        _bonusAllocationRepositoryMock
            .Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusAllocationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult { Records = [] });

        var createCashBonusAllocationRequest = new CreateCashBonusAllocationRequest()
        {
            UserRoleId = 12,
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusConfigurationId = 1,
            AssignedByAdminId = 188,
            Comment = "My Long Comment",
            AdminPermissionLevel = EAdminPermissionLevel.BonusConfigurationAdmin
        };

        _cashierServiceClient.Setup(mock => mock.UserEvents
                .GetFilteredAsync(It.IsAny<int>(), It.IsAny<EUserProductEventType[]>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserEventsResponseApi
            {
                IsSuccess = true,
                Data = []
            });

        //act
        var result = await _cashBonusAllocationProcessor.TryAllocateCashBonusAsync(createCashBonusAllocationRequest, CancellationToken.None);

        //assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(result.ErrorMessage, "Cash bonus not allocated - User is not a depositor");;
    }
    
    [TestMethod]
    public async Task TryAllocateCashBonusAsync_WithSufficientPermission_Pass()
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
            BonusType = EBonusType.Cash,
            MaxBonusCountPerUser = 6
        };
        _configurationServiceMock
            .Setup(mock => mock.GetFilteredAsync(
                It.IsAny<GetBonusConfigurationsFilteredRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([configuration]);
        
        _bonusAllocationRepositoryMock
            .Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusAllocationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult { Records = [] });

        var createCashBonusAllocationRequest = new CreateCashBonusAllocationRequest()
        {
            UserRoleId = 12,
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusConfigurationId = 1,
            AssignedByAdminId = 188,
            Comment = "My Long Comment",
            AdminPermissionLevel = EAdminPermissionLevel.BonusConfigurationAdmin
        };
        
        _cashierServiceClient.Setup(mock => mock.UserEvents
                .GetFilteredAsync(It.IsAny<int>(), It.IsAny<EUserProductEventType[]>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserEventsResponseApi
            {
                IsSuccess = true,
                Data = [new UserEventApi()]
            });

        //act
        var result = await _cashBonusAllocationProcessor.TryAllocateCashBonusAsync(createCashBonusAllocationRequest, CancellationToken.None);

        //assert
        Assert.IsTrue(result.IsSuccess);
    }
    
    [TestMethod]
    public async Task TryAllocateCashBonusAsync_WithoutSufficientPermission_Fails()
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
            BonusType = EBonusType.Cash,
            MaxBonusCountPerUser = 6
        };
        _configurationServiceMock
            .Setup(mock => mock.GetFilteredAsync(
                It.IsAny<GetBonusConfigurationsFilteredRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([configuration]);
        
        _bonusAllocationRepositoryMock
            .Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusAllocationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult { Records = [] });

        var createCashBonusAllocationRequest = new CreateCashBonusAllocationRequest()
        {
            UserRoleId = 12,
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusConfigurationId = 1,
            AssignedByAdminId = 188,
            Comment = "My Long Comment",
            AdminPermissionLevel = EAdminPermissionLevel.BonusSupport
        };
        
        _cashierServiceClient.Setup(mock => mock.UserEvents
                .GetFilteredAsync(It.IsAny<int>(), It.IsAny<EUserProductEventType[]>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserEventsResponseApi
            {
                IsSuccess = true,
                Data = [new UserEventApi()]
            });

        //act
        var result = await _cashBonusAllocationProcessor.TryAllocateCashBonusAsync(createCashBonusAllocationRequest, CancellationToken.None);

        //assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(EGeneralErrorType.ValidationError, result.ErrorType);
        Assert.AreEqual("Permission level not sufficient to allocate a cash bonus.", result.ErrorMessage);
    }
    
    [TestMethod]
    public async Task TryAllocateCashBonusAsync_BonusConfigurationIdNotFound()
    {
        //arrange
        _configurationServiceMock
            .Setup(mock => mock.GetFilteredAsync(
                It.IsAny<GetBonusConfigurationsFilteredRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        
        var cashBonusAllocationRequest = new CreateCashBonusAllocationRequest()
        {
            UserRoleId = 12,
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusConfigurationId = 1,
            AssignedByAdminId = 188,
            Comment = "My Long Comment",
            AdminPermissionLevel = EAdminPermissionLevel.BonusConfigurationAdmin
        };

        const string expectedErrorMessage = "Bonus configuration not found or found more than one bonus configuration with the same id.";

        _cashierServiceClient.Setup(mock => mock.UserEvents
                .GetFilteredAsync(It.IsAny<int>(), It.IsAny<EUserProductEventType[]>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserEventsResponseApi
            {
                IsSuccess = true,
                Data = [new UserEventApi()]
            });
        
        //act
        var result = await _cashBonusAllocationProcessor.TryAllocateCashBonusAsync(cashBonusAllocationRequest, CancellationToken.None);

        //assert
        Assert.IsFalse(result.IsSuccess);
        Assert.IsNull(result.SelectedBonusConfiguration);
        Assert.IsNull(result.EligibleBonusType);
        Assert.AreEqual(expectedErrorMessage, result.ErrorMessage);
        Assert.AreEqual(EGeneralErrorType.ValidationError, result.ErrorType);
    }
    
    [TestMethod]
    public async Task TryAllocateCashBonusAsync_AllocatedToManyTimes_Fails()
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
            BonusType = EBonusType.Cash,
            MaxBonusCountPerUser = 1
        };
        _configurationServiceMock
            .Setup(mock => mock.GetFilteredAsync(
                It.IsAny<GetBonusConfigurationsFilteredRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([configuration]);
        
        _bonusAllocationRepositoryMock
            .Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusAllocationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult { Records = [ new BonusAllocationBundle(), new BonusAllocationBundle() ] });

        var createCashBonusAllocationRequest = new CreateCashBonusAllocationRequest()
        {
            UserRoleId = 12,
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusConfigurationId = 1,
            AssignedByAdminId = 188,
            Comment = "My Long Comment",
            AdminPermissionLevel = EAdminPermissionLevel.BonusConfigurationAdmin
        };
        const string expectedErrorMessage = "Cannot allocate bonus - validation failed. User has reached the maximum number of bonuses from this configuration!";

        _cashierServiceClient.Setup(mock => mock.UserEvents
                .GetFilteredAsync(It.IsAny<int>(), It.IsAny<EUserProductEventType[]>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserEventsResponseApi
            {
                IsSuccess = true,
                Data = [new UserEventApi()]
            });
        
        //act
        var result = await _cashBonusAllocationProcessor.TryAllocateCashBonusAsync(createCashBonusAllocationRequest, CancellationToken.None);

        //assert
        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(result.ErrorMessage, expectedErrorMessage);
    }
    
    [TestMethod]
    public async Task TryAllocateAsync_TwoCashBonusAllocationsAsync_Pass()
    {
        //arrange
        _bonusAllocationRepositoryMock
            .Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusAllocationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult { Records = [] });
        
        var firstBonusConfiguration = new BonusConfiguration
        {
            Name = "n",
            BonusConfigurationId = 1,
            Revision = 2,
            BonusAmountInUsd = 1,
            EventType = EBonusEventType.InviteAFriend,
            IsEnabled = true,
            BonusType = EBonusType.Cash,
            MaxBonusCountPerUser = 6
        };
        
        _configurationServiceMock
            .Setup(mock => mock.GetFilteredAsync(
                It.IsAny<GetBonusConfigurationsFilteredRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([firstBonusConfiguration]);

        var createCashBonusAllocationRequest = new CreateCashBonusAllocationRequest()
        {
            UserRoleId = 12,
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusConfigurationId = 1,
            AssignedByAdminId = 188,
            Comment = "My Long Comment",
            AdminPermissionLevel = EAdminPermissionLevel.BonusConfigurationAdmin
        };
        
        _cashierServiceClient.Setup(mock => mock.UserEvents
                .GetFilteredAsync(It.IsAny<int>(), It.IsAny<EUserProductEventType[]>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new UserEventsResponseApi
            {
                IsSuccess = true,
                Data = [new UserEventApi()]
            });

        //act
        var result1 = await _cashBonusAllocationProcessor.TryAllocateCashBonusAsync(createCashBonusAllocationRequest, CancellationToken.None);
        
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
            EventType = EBonusEventType.InviteAFriend,
            IsEnabled = true,
            BonusType = EBonusType.Cash,
            MaxBonusCountPerUser = 2
        };
        _configurationServiceMock.Setup(mock => mock.GetFilteredAsync(
                It.IsAny<GetBonusConfigurationsFilteredRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([secondBonusConfiguration]);
        
        createCashBonusAllocationRequest = new CreateCashBonusAllocationRequest()
        {
            UserRoleId = 12,
            ProductType = EProductType.Futures,
            RegulationType = ERegulationType.CFTC,
            BonusConfigurationId = 2,
            AssignedByAdminId = 188,
            Comment = "My Long Comment",
            AdminPermissionLevel = EAdminPermissionLevel.BonusConfigurationAdmin
        };
        
        // act
        var result2 = await _cashBonusAllocationProcessor.TryAllocateCashBonusAsync(createCashBonusAllocationRequest, CancellationToken.None);
        
        // assert
        Assert.IsTrue(result2.IsSuccess);
        Assert.AreEqual(secondBonusConfiguration, result2.SelectedBonusConfiguration);
        Assert.IsNull(result2.EligibleBonusType);
    }
}