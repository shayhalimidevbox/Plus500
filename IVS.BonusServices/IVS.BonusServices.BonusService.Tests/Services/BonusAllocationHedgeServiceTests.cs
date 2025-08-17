using IVS.BonusServices.BonusService.Client.ClientApi.Events;
using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Configuration;
using IVS.BonusServices.BonusService.Extensions;
using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.BonusServices.BonusService.Model.Configuration;
using IVS.BonusServices.BonusService.Repositories;
using IVS.BonusServices.BonusService.Services;
using IVS.Infrastructure.Rabbit.Abstractions;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace IVS.BonusService.Tests.Services;

[TestClass]
public class BonusAllocationHedgeServiceTests
{
    private BonusAllocationHedge _bonusAllocationHedgeService = null!;
    private Mock<IBonusAllocationRepository> _bonusAllocationRepositoryMock = null!;
    private Mock<IBonusConfigurationRepository> _bonusConfigurationRepositoryMock = null!;
    private Mock<IRabbitClient> _rabbitClientMock;
    private IBonusAllocationHedgeRepositoryAccessor _bonusAllocationHedgeRepositoryAccessor = null!;
    private DateTime _startOfMonthDate;
    private readonly ServiceIdentityOptions _serviceIdentityOptions;

    public BonusAllocationHedgeServiceTests()
    {
        _serviceIdentityOptions = new ServiceIdentityOptions
        {
            IdentityName = "instance1"
        };
    }

    [TestInitialize]
    public void Initialize()
    {
        _startOfMonthDate = DateTime.UtcNow.ToStartOfMonthDate();
        _bonusAllocationRepositoryMock = new Mock<IBonusAllocationRepository>();
        _bonusConfigurationRepositoryMock = new Mock<IBonusConfigurationRepository>();
        _rabbitClientMock = new Mock<IRabbitClient>();

        var serviceProvider = new Mock<IServiceProvider>();
        serviceProvider
            .Setup(x => x.GetService(typeof(IBonusAllocationRepository)))
            .Returns(_bonusAllocationRepositoryMock.Object);

        serviceProvider
            .Setup(x => x.GetService(typeof(IBonusConfigurationRepository)))
            .Returns(_bonusConfigurationRepositoryMock.Object);

        var serviceScope = new Mock<IServiceScope>();
        serviceScope.Setup(x => x.ServiceProvider).Returns(serviceProvider.Object);

        var serviceScopeFactory = new Mock<IServiceScopeFactory>();
        serviceScopeFactory
            .Setup(x => x.CreateScope())
            .Returns(serviceScope.Object);

        serviceProvider
            .Setup(x => x.GetService(typeof(IServiceScopeFactory)))
            .Returns(serviceScopeFactory.Object);

        _bonusAllocationHedgeRepositoryAccessor =
            new BonusAllocationHedgeRepositoryAccessor(serviceScopeFactory.Object);
        _bonusAllocationHedgeService = new BonusAllocationHedge(_rabbitClientMock.Object,
            _bonusAllocationHedgeRepositoryAccessor,
            NullLogger<BonusAllocationHedge>.Instance
            , new OptionsWrapper<ServiceIdentityOptions>(_serviceIdentityOptions));
    }

    [TestMethod]
    public async Task HappyHappy()
    {
        var commissionCreditConfiguration = new BonusConfiguration
        {
            Name = "n",
            BonusConfigurationId = 1,
            Revision = 2,
            BonusAmountInUsd = 1,
            EventType = EBonusEventType.InitialDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 1,
            TimeToLiveDays = 10,
            BonusType = EBonusType.CommissionCredit,
            MaxAllocationAmountInUsd = 1000
        };
        var cashConfiguration = new BonusConfiguration
        {
            Name = "Cash Bonus",
            BonusConfigurationId = 2,
            Revision = 2,
            BonusAmountInUsd = 1,
            EventType = EBonusEventType.InviteAFriend,
            IsEnabled = true,
            BonusType = EBonusType.Cash,
        };
        _bonusConfigurationRepositoryMock.Setup(mock => 
                mock.GetFilteredAsync( It.IsAny<GetBonusConfigurationsFilteredRequest>(),It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration>{ commissionCreditConfiguration, cashConfiguration });
        var expectedCommissionCreditAllocation = new BonusAllocation
        {
            BonusConfigurationId = commissionCreditConfiguration.BonusConfigurationId,
            Revision = commissionCreditConfiguration.Revision,
            LastUpdateDate = _startOfMonthDate,
            UserRoleId = 12,
            RemainingAmountInUserCurrency = 1,
            CreationDate = _startOfMonthDate.AddSeconds(1),
            BonusAllocationId = 2,
            Status = EBonusAllocationStatus.Allocated,
            BonusAmountInUserCurrency = 10
        };
        var expectedCashAllocation = new BonusAllocation
        {
            BonusConfigurationId = cashConfiguration.BonusConfigurationId,
            Revision = cashConfiguration.Revision,
            LastUpdateDate = _startOfMonthDate,
            UserRoleId = 12,
            RemainingAmountInUserCurrency = 0,
            CreationDate = _startOfMonthDate.AddSeconds(1),
            BonusAllocationId = 3,
            Status = EBonusAllocationStatus.Fulfilled,
            BonusAmountInUserCurrency = 1000,
            Comment = "My Long Comment",
            AssignedByAdminId = 12345
        };
        _bonusAllocationRepositoryMock
            .Setup(x => x.GetFilteredAsync(It.Is<GetBonusAllocationsFilteredRequest>(req => 
                req.BonusTypes != null && req.BonusTypes.Contains(EBonusType.CommissionCredit)), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 1,
                Records = [ new BonusAllocationBundle { BonusAllocation = expectedCommissionCreditAllocation }]
            });
        _bonusAllocationRepositoryMock
            .Setup(x => x.GetFilteredAsync(It.Is<GetBonusAllocationsFilteredRequest>(req => 
                req.BonusTypes != null && req.BonusTypes.Contains(EBonusType.Cash)), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 1,
                Records = [ new BonusAllocationBundle { BonusAllocation = expectedCashAllocation }]
            });
        await _bonusAllocationHedgeService.InitAsync(CancellationToken.None);
        var canAllocateBonus = _bonusAllocationHedgeService.CanAllocateBonus(EBonusType.CommissionCredit,
            commissionCreditConfiguration.BonusConfigurationId, 100);
        Assert.IsTrue(canAllocateBonus);

    }

    [TestMethod]
    public async Task CantAllocate()
    {
        var commissionCreditConfiguration = new BonusConfiguration
        {
            Name = "n",
            BonusConfigurationId = 1,
            Revision = 2,
            BonusAmountInUsd = 1,
            EventType = EBonusEventType.InitialDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 1,
            TimeToLiveDays = 10,
            BonusType = EBonusType.CommissionCredit,
            MaxAllocationAmountInUsd = 1000
        };
        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusConfigurationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration> { commissionCreditConfiguration });
        var expectedCommissionCreditAllocation = new BonusAllocation
        {
            BonusConfigurationId = commissionCreditConfiguration.BonusConfigurationId,
            Revision = commissionCreditConfiguration.Revision,
            LastUpdateDate = _startOfMonthDate,
            UserRoleId = 12,
            RemainingAmountInUserCurrency = 1,
            CreationDate = _startOfMonthDate.AddSeconds(1),
            BonusAllocationId = 2,
            Status = EBonusAllocationStatus.Allocated,
            BonusAmountInUserCurrency = 1000
        };
        _bonusAllocationRepositoryMock
            .Setup(x => x.GetFilteredAsync(It.Is<GetBonusAllocationsFilteredRequest>(req => 
                req.BonusTypes != null && 
                req.BonusTypes.Contains(EBonusType.CommissionCredit)), 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 1,
                Records =
                [
                    new BonusAllocationBundle
                    {
                        BonusAllocation = expectedCommissionCreditAllocation
                    }
                ]
            });
        _bonusAllocationRepositoryMock
            .Setup(x => x.GetFilteredAsync(It.Is<GetBonusAllocationsFilteredRequest>(req => 
                req.BonusTypes != null && 
                !req.BonusTypes.Contains(EBonusType.CommissionCredit)), 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 1,
                Records = []
            });
        await _bonusAllocationHedgeService.InitAsync(CancellationToken.None);
        var canAllocateBonus = _bonusAllocationHedgeService.CanAllocateBonus(EBonusType.CommissionCredit,
            commissionCreditConfiguration.BonusConfigurationId, 100);
        Assert.IsFalse(canAllocateBonus);
        _bonusConfigurationRepositoryMock.Verify(mock => mock.GetFilteredAsync(It.IsAny<GetBonusConfigurationsFilteredRequest>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [TestMethod]
    public async Task NewBonusConfigurations()
    {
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
            BonusType = EBonusType.CommissionCredit,
            MaxAllocationAmountInUsd = 1000
        };

        var newConfiguration = new BonusConfiguration
        {
            Name = "n",
            BonusConfigurationId = 2,
            Revision = 2,
            BonusAmountInUsd = 1,
            EventType = EBonusEventType.InitialDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 1,
            TimeToLiveDays = 10,
            BonusType = EBonusType.CommissionCredit,
            MaxAllocationAmountInUsd = 1000
        };

        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusConfigurationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration> { configuration });
        var expectedAllocation = new BonusAllocation
        {
            BonusConfigurationId = configuration.BonusConfigurationId,
            Revision = configuration.Revision,
            LastUpdateDate = _startOfMonthDate,
            UserRoleId = 12,
            RemainingAmountInUserCurrency = 1,
            CreationDate = _startOfMonthDate.AddSeconds(1),
            BonusAllocationId = 2,
            Status = EBonusAllocationStatus.Allocated,
            BonusAmountInUserCurrency = 1000
        };
        _bonusAllocationRepositoryMock
            .Setup(x => x.GetFilteredAsync(It.Is<GetBonusAllocationsFilteredRequest>(req => 
                req.BonusTypes != null && 
                req.BonusTypes.Contains(EBonusType.CommissionCredit)), 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 1,
                Records =
                [
                    new BonusAllocationBundle
                    {
                        BonusAllocation = expectedAllocation
                    }
                ]
            });
        _bonusAllocationRepositoryMock
            .Setup(x => x.GetFilteredAsync(It.Is<GetBonusAllocationsFilteredRequest>(req => 
                req.BonusTypes != null && 
                !req.BonusTypes.Contains(EBonusType.CommissionCredit)), 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 1,
                Records = []
            });
        await _bonusAllocationHedgeService.InitAsync(CancellationToken.None);


        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusConfigurationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration> { configuration, newConfiguration });
        

        var canAllocateBonus = _bonusAllocationHedgeService.CanAllocateBonus(EBonusType.CommissionCredit,
            newConfiguration.BonusConfigurationId, 100);



        Assert.IsTrue(canAllocateBonus);
        _bonusConfigurationRepositoryMock.Verify(mock=>mock.GetFilteredAsync( It.IsAny<GetBonusConfigurationsFilteredRequest>(), It.IsAny<CancellationToken>()),Times.Once);

    }

    [TestMethod]
    public async Task NewBonusConfigurations_AllocationEvent_Happy()
    {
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
            BonusType = EBonusType.CommissionCredit,
            MaxAllocationAmountInUsd = 1000
        };

        var newConfiguration = new BonusConfiguration
        {
            Name = "n",
            BonusConfigurationId = 2,
            Revision = 2,
            BonusAmountInUsd = 1,
            EventType = EBonusEventType.InitialDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 1,
            TimeToLiveDays = 10,
            BonusType = EBonusType.CommissionCredit,
            MaxAllocationAmountInUsd = 1000
        };

        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusConfigurationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration> { configuration });




        var expectedAllocation = new BonusAllocation
        {
            BonusConfigurationId = configuration.BonusConfigurationId,
            Revision = configuration.Revision,
            LastUpdateDate = _startOfMonthDate,
            UserRoleId = 12,
            RemainingAmountInUserCurrency = 1,
            CreationDate = _startOfMonthDate.AddSeconds(1),
            BonusAllocationId = 2,
            Status = EBonusAllocationStatus.Allocated,
            BonusAmountInUserCurrency = 1000
        };
        _bonusAllocationRepositoryMock
            .Setup(x => x.GetFilteredAsync(It.Is<GetBonusAllocationsFilteredRequest>(req => 
                req.BonusTypes != null && 
                req.BonusTypes.Contains(EBonusType.CommissionCredit)), 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 1,
                Records =
                [
                    new BonusAllocationBundle
                    {
                        BonusAllocation = expectedAllocation
                    }
                ]
            });
        _bonusAllocationRepositoryMock
            .Setup(x => x.GetFilteredAsync(It.Is<GetBonusAllocationsFilteredRequest>(req => 
                    req.BonusTypes != null && 
                    !req.BonusTypes.Contains(EBonusType.CommissionCredit)), 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 0,
                Records = []
            });
        
        _bonusAllocationRepositoryMock
            .Setup(x => x.GetFilteredAsync(It.Is<GetBonusAllocationsFilteredRequest>(x => 
                x.BonusConfigurationId == newConfiguration.BonusConfigurationId ||
                (x.BonusTypes != null && !x.BonusTypes.Contains(EBonusType.CommissionCredit))), 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 0,
                Records = new List<BonusAllocationBundle>()
            });
        
        _bonusAllocationRepositoryMock
            .Setup(x => x.GetFilteredAsync(It.Is<GetBonusAllocationsFilteredRequest>(x => 
                x.BonusConfigurationId == null &&
                x.BonusTypes != null &&
                x.BonusTypes.Contains(EBonusType.CommissionCredit)), 
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 1,
                Records = new List<BonusAllocationBundle>
                {
                    new()
                    {
                        BonusAllocation = expectedAllocation
                    }
                }
            });

        await _bonusAllocationHedgeService.InitAsync(CancellationToken.None);


        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusConfigurationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration> { configuration, newConfiguration });
        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetByIdAsync(newConfiguration.BonusConfigurationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(newConfiguration);
        await _bonusAllocationHedgeService.HandleBonusAllocationUpdateEventAsync(
            new BonusAllocationUpdateEvent
            {
                BonusConfigurationId = newConfiguration.BonusConfigurationId, BonusType = EBonusType.CommissionCredit,
                IsAllocated = true
            }, null);
        var canAllocateBonus = _bonusAllocationHedgeService.CanAllocateBonus(EBonusType.CommissionCredit,
            newConfiguration.BonusConfigurationId, 100);

        Assert.IsTrue(canAllocateBonus);
    }

    [TestMethod]
    public async Task NewBonusConfigurations_AllocationEvent_NoGrant()
    {
        const long configurationId = 1;
        const long newConfigurationId = 2;
        var configuration = new BonusConfiguration
        {
            Name = "n",
            BonusConfigurationId = configurationId,
            Revision = 2,
            BonusAmountInUsd = 1,
            EventType = EBonusEventType.InitialDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 1,
            TimeToLiveDays = 10,
            BonusType = EBonusType.CommissionCredit,
            MaxAllocationAmountInUsd = 1000
        };

        var newConfiguration = new BonusConfiguration
        {
            Name = "n",
            BonusConfigurationId = newConfigurationId,
            Revision = 2,
            BonusAmountInUsd = 1,
            EventType = EBonusEventType.InitialDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 1,
            TimeToLiveDays = 10,
            BonusType = EBonusType.CommissionCredit,
            MaxAllocationAmountInUsd = 1000
        };

        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusConfigurationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration> { configuration });




        var expectedAllocation = new BonusAllocation
        {
            BonusConfigurationId = configuration.BonusConfigurationId,
            Revision = configuration.Revision,
            LastUpdateDate = _startOfMonthDate,
            UserRoleId = 12,
            RemainingAmountInUserCurrency = 1,
            CreationDate = _startOfMonthDate.AddSeconds(1),
            BonusAllocationId = 2,
            Status = EBonusAllocationStatus.Allocated,
            BonusAmountInUserCurrency = 1000
        };

        var expectedNewAllocation = new BonusAllocation
        {
            BonusConfigurationId = newConfiguration.BonusConfigurationId,
            Revision = configuration.Revision,
            LastUpdateDate = _startOfMonthDate,
            UserRoleId = 12,
            RemainingAmountInUserCurrency = 1,
            CreationDate = _startOfMonthDate.AddSeconds(1),
            BonusAllocationId = 2,
            Status = EBonusAllocationStatus.Allocated,
            BonusAmountInUserCurrency = 1000
        };

        _bonusAllocationRepositoryMock
            .Setup(x => x.GetFilteredAsync(It.IsAny<GetBonusAllocationsFilteredRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((GetBonusAllocationsFilteredRequest request, CancellationToken _) =>
            {
                var result = new GetBonusAllocationsFilteredResult
                {
                    IsSuccess = true,
                    TotalRecords = 1,
                    Records = new List<BonusAllocationBundle>()
                };
                switch (request.BonusConfigurationId)
                {
                    case configurationId:
                        result.Records.Add(new BonusAllocationBundle { BonusAllocation = expectedAllocation });
                        break;
                    case newConfigurationId:
                        result.Records.Add(new BonusAllocationBundle { BonusAllocation = expectedNewAllocation });
                        break;
                    case null:
                        if (request.BonusTypes != null && request.BonusTypes.Contains(EBonusType.CommissionCredit))
                        {
                            result.Records.Add(new BonusAllocationBundle { BonusAllocation = expectedAllocation });
                        }
                        else // Cash Bonus
                        {
                            result.TotalRecords = 0;
                        }
                        break;
                }
                return result;
            });
           
        await _bonusAllocationHedgeService.InitAsync(CancellationToken.None);


        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusConfigurationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration> { configuration, newConfiguration });
        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetByIdAsync(newConfiguration.BonusConfigurationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(newConfiguration);
        await _bonusAllocationHedgeService.HandleBonusAllocationUpdateEventAsync(
            new BonusAllocationUpdateEvent
            {
                BonusConfigurationId = newConfiguration.BonusConfigurationId,
                BonusType = EBonusType.CommissionCredit,
                IsAllocated = true,
                AllocationCreationDate = expectedAllocation.CreationDate
            }, null);
        var canAllocateBonus = _bonusAllocationHedgeService.CanAllocateBonus(EBonusType.CommissionCredit,
            newConfiguration.BonusConfigurationId, 100);

        Assert.IsFalse(canAllocateBonus);
    }

    [TestMethod]
    public async Task NewBonusConfigurations_OldEvent()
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
            BonusType = EBonusType.CommissionCredit,
            MaxAllocationAmountInUsd = 1000
        };

        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusConfigurationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration> { configuration });
        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetByIdAsync(It.IsAny<long>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(configuration);
        _bonusAllocationRepositoryMock
            .Setup(x => x.GetFilteredAsync(It.IsAny<GetBonusAllocationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 1,
                Records = new List<BonusAllocationBundle>()
            });

        await _bonusAllocationHedgeService.InitAsync(CancellationToken.None);

        //act

        await _bonusAllocationHedgeService.HandleBonusAllocationUpdateEventAsync(
            new BonusAllocationUpdateEvent
            {
                BonusConfigurationId = configuration.BonusConfigurationId,
                BonusType = EBonusType.CommissionCredit,
                IsAllocated = true,
                AllocationCreationDate = DateTime.UtcNow.AddMonths(-1),
                BonusAmount = 1000
            }, null);
        var canAllocateBonus = _bonusAllocationHedgeService.CanAllocateBonus(EBonusType.CommissionCredit,
            configuration.BonusConfigurationId, 100);
        //assert
        Assert.IsTrue(canAllocateBonus);
    }

    [TestMethod]
    public async Task NewBonusConfigurations_NewEvent()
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
            BonusType = EBonusType.CommissionCredit,
            MaxAllocationAmountInUsd = 1000
        };

        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusConfigurationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration> { configuration });
        _bonusConfigurationRepositoryMock.Setup(mock => mock.GetByIdAsync(It.IsAny<long>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(configuration);

        _bonusAllocationRepositoryMock
            .Setup(x => x.GetFilteredAsync(It.IsAny<GetBonusAllocationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 0,
                Records = new List<BonusAllocationBundle>()
            });

        await _bonusAllocationHedgeService.InitAsync(CancellationToken.None);
        //act

        await _bonusAllocationHedgeService.HandleBonusAllocationUpdateEventAsync(
            new BonusAllocationUpdateEvent
            {
                BonusConfigurationId = configuration.BonusConfigurationId,
                BonusType = EBonusType.CommissionCredit,
                IsAllocated = true,
                AllocationCreationDate = DateTime.UtcNow,
                BonusAmount = 1000
            }, null);
        var canAllocateBonus = _bonusAllocationHedgeService.CanAllocateBonus(EBonusType.CommissionCredit,
            configuration.BonusConfigurationId, 100);
        //assert
        Assert.IsFalse(canAllocateBonus);
    }
    
    [TestMethod]
    public async Task NewBonusConfigurations_EventTypeWithNoMaxAllocationAmountInUsd()
    {
        // Arrange
        var commissionCreditConfiguration = new BonusConfiguration
        {
            Name = "n",
            BonusConfigurationId = 1,
            Revision = 2,
            BonusAmountInUsd = 1,
            EventType = EBonusEventType.OngoingBonus,
            IsEnabled = true,
            MinDepositAmountInUsd = 1,
            TimeToLiveDays = 10,
            BonusType = EBonusType.CommissionCredit,
        };
        
        _bonusConfigurationRepositoryMock.Setup(mock => 
                mock.GetFilteredAsync( It.IsAny<GetBonusConfigurationsFilteredRequest>(),It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<BonusConfiguration>{ commissionCreditConfiguration });
        var expectedCommissionCreditAllocation = new BonusAllocation
        {
            BonusConfigurationId = commissionCreditConfiguration.BonusConfigurationId,
            Revision = commissionCreditConfiguration.Revision,
            LastUpdateDate = _startOfMonthDate,
            UserRoleId = 12,
            RemainingAmountInUserCurrency = 1,
            CreationDate = _startOfMonthDate.AddSeconds(1),
            BonusAllocationId = 2,
            Status = EBonusAllocationStatus.Allocated,
        };
        
        _bonusAllocationRepositoryMock
            .Setup(x => x.GetFilteredAsync(It.IsAny<GetBonusAllocationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((GetBonusAllocationsFilteredRequest request, CancellationToken _) =>
            {
                var result = new GetBonusAllocationsFilteredResult
                {
                    IsSuccess = true,
                    TotalRecords = 0,
                    Records = new List<BonusAllocationBundle>()
                };

                if (request.BonusTypes is null || !request.BonusTypes.Contains(EBonusType.CommissionCredit))
                {
                    return result;
                }
                
                result.TotalRecords = 1;
                result.Records.Add(new BonusAllocationBundle { BonusAllocation = expectedCommissionCreditAllocation });
                return result;
            });
        
        // Act
        await _bonusAllocationHedgeService.InitAsync(CancellationToken.None);
        var canAllocateBonus = _bonusAllocationHedgeService.CanAllocateBonus(EBonusType.CommissionCredit,
            commissionCreditConfiguration.BonusConfigurationId, 100);
        
        // Assert
        Assert.IsTrue(canAllocateBonus);
    }
}