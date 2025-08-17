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
public class MultipleOngoingBonusAllocationProcessorTests
{
    private Mock<IBonusAllocationService> _bonusAllocationServiceMock = null!;
    private Mock<IEventsPublisher> _eventsPublisherMock = null!;
    private readonly Mapper _mapper;
    private FuturesCommissionHandler _futuresCommissionHandler = null!;

    public MultipleOngoingBonusAllocationProcessorTests()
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
    public async Task HandleCommissionEventAsync_InitialBonusesAndOngoingBonusTest()
    {
        // Arrange
        var config1 = new BonusConfigurationLog()
        {
            Name = "InitialDeposit",
            BonusConfigurationId = 2,
            Revision = 1,
            BonusAmountInUsd = 10,
            EventType = EBonusEventType.InitialDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 1,
            TimeToLiveDays = 20,
            BonusType = EBonusType.CommissionCredit
        };

        var config2 = new BonusConfigurationLog()
        {
            Name = "OngoingDeposit",
            BonusConfigurationId = 3,
            Revision = 1,
            BonusAmountInUsd = 5,
            EventType = EBonusEventType.OngoingDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 1,
            TimeToLiveDays = 15,
            BonusType = EBonusType.CommissionCredit
        };

        var allocation1 = new BonusAllocation()
        {
            BonusConfigurationId = config1.BonusConfigurationId,
            Revision = config1.Revision,
            UserRoleId = 12,
            RemainingAmountInUserCurrency = 10,
            CreationDate = DateTime.UtcNow,
            BonusAllocationId = 101,
            Status = EBonusAllocationStatus.Allocated,
            ExpiryDate = DateTime.UtcNow.AddDays(config1.TimeToLiveDays.Value)
        };

        var allocation2 = new BonusAllocation()
        {
            BonusConfigurationId = config2.BonusConfigurationId,
            Revision = config2.Revision,
            UserRoleId = 12,
            RemainingAmountInUserCurrency = 5,
            CreationDate = DateTime.UtcNow,
            BonusAllocationId = 102,
            Status = EBonusAllocationStatus.Allocated,
            ExpiryDate = DateTime.UtcNow.AddDays(config2.TimeToLiveDays.Value)
        };

        _bonusAllocationServiceMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusAllocationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 2,
                Records = new List<BonusAllocationBundle>
                {
                    new() { BonusAllocation = allocation2, BonusConfigurationLog = config2 },
                    new() { BonusAllocation = allocation1, BonusConfigurationLog = config1 }
                }
            });
        
        _bonusAllocationServiceMock.Setup(mock => mock.UpdateAsync(It.IsAny<BonusAllocation>(),
                It.IsAny<List<BonusAllocationUpdateRequest>>(), true,It.IsAny<CancellationToken>()))
            .ReturnsAsync(new BonusAllocationUpdateResult()
            {
                IsSuccess = true,
            });

        var commissionEvent = new FuturesCommission()
        {
            AmountInUsd = 7,
            AmountInUserCurrency = 7,
            CommissionId = 300,
            CreationDate = DateTime.UtcNow,
            Type = ECommissionType.Plus500TradingCommission
        };

        var futuresUserRoleCommissions = new FuturesUserRoleCommissions()
        {
            Commissions = new[] { commissionEvent },
            UserRoleId = allocation1.UserRoleId,
            TradeId = 1235
        };

        // Act
        var result = await _futuresCommissionHandler.HandleCommissionEventAsync(futuresUserRoleCommissions);
        
        //assert
        _bonusAllocationServiceMock.Verify(mock => mock.UpdateAsync(allocation2, It.Is<List<BonusAllocationUpdateRequest>>(
            modifiedAllocations =>
                modifiedAllocations.Any(modifiedAllocation => modifiedAllocation.ModifiedAllocation.BonusAllocationId == allocation2.BonusAllocationId &&
                                                              modifiedAllocation.ModifiedAllocation.RemainingAmountInUserCurrency == 0 &&
                                                              modifiedAllocation.ModifiedAllocation.Status == EBonusAllocationStatus.Fulfilled &&
                                                              modifiedAllocation.TriggerId == commissionEvent.CommissionId)), false,It.IsAny<CancellationToken>()),Times.Once);
        
        _bonusAllocationServiceMock.Verify(mock => mock.UpdateAsync(allocation1, It.Is<List<BonusAllocationUpdateRequest>>(
            modifiedAllocations =>
                modifiedAllocations.Any(modifiedAllocation => modifiedAllocation.ModifiedAllocation.BonusAllocationId == allocation1.BonusAllocationId &&
                                                              modifiedAllocation.ModifiedAllocation.RemainingAmountInUserCurrency == 8 &&
                                                              modifiedAllocation.ModifiedAllocation.Status == EBonusAllocationStatus.PartiallyUsed &&
                                                              modifiedAllocation.TriggerId == commissionEvent.CommissionId)), true,It.IsAny<CancellationToken>()),Times.Once);
        Assert.IsFalse(result.ShouldRetry);

        _eventsPublisherMock.Verify(mock => mock.PublishAllocationSummaryAsync(
            It.IsAny<long>(), 
            It.IsAny<BonusTypeSummary>(), 
            It.IsAny<CancellationToken>()), Times.Exactly(2));
        _eventsPublisherMock.Verify(mock => mock.PublishBonusAllocationChange(It.Is<BonusAllocation>(ba => ba.BonusAllocationId == allocation2.BonusAllocationId), EBonusType.CommissionCredit, EProductType.Futures, It.IsAny<CancellationToken>()), Times.Once);
        _eventsPublisherMock.Verify(mock => mock.PublishCommissionRefundAsync(It.Is<BonusAllocation>(allocation => allocation.UserRoleId == allocation2.UserRoleId), commissionEvent.AmountInUserCurrency, EProductType.Futures, futuresUserRoleCommissions.TradeId, It.IsAny<CancellationToken>()), Times.Never);
    }
    
    [TestMethod] 
    public async Task HandleCommissionEventAsync_MultipleBonusesUsingOnlyOneTest()
    {
        // Arrange
        var config1 = new BonusConfigurationLog()
        {
            Name = "Config1",
            BonusConfigurationId = 2,
            Revision = 1,
            BonusAmountInUsd = 10,
            EventType = EBonusEventType.OngoingBonus,
            IsEnabled = true,
            MinDepositAmountInUsd = 1,
            TimeToLiveDays = 20,
            BonusType = EBonusType.CommissionCredit
        };

        var config2 = new BonusConfigurationLog()
        {
            Name = "Config2",
            BonusConfigurationId = 3,
            Revision = 1,
            BonusAmountInUsd = 5,
            EventType = EBonusEventType.OngoingDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 1,
            TimeToLiveDays = 15,
            BonusType = EBonusType.CommissionCredit
        };

        var allocation1 = new BonusAllocation()
        {
            BonusConfigurationId = config1.BonusConfigurationId,
            Revision = config1.Revision,
            UserRoleId = 12,
            RemainingAmountInUserCurrency = 10,
            CreationDate = DateTime.UtcNow.AddDays(-10),
            BonusAllocationId = 101,
            Status = EBonusAllocationStatus.Allocated,
            ExpiryDate = DateTime.UtcNow.AddDays(config1.TimeToLiveDays.Value)
        };

        var allocation2 = new BonusAllocation()
        {
            BonusConfigurationId = config2.BonusConfigurationId,
            Revision = config2.Revision,
            UserRoleId = 12,
            RemainingAmountInUserCurrency = 5,
            CreationDate = DateTime.UtcNow.AddDays(-5),
            BonusAllocationId = 102,
            Status = EBonusAllocationStatus.Allocated,
            ExpiryDate = DateTime.UtcNow.AddDays(config2.TimeToLiveDays.Value)
        };

        _bonusAllocationServiceMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusAllocationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 2,
                Records = new List<BonusAllocationBundle>
                {
                    new() { BonusAllocation = allocation2, BonusConfigurationLog = config2 },
                    new() { BonusAllocation = allocation1, BonusConfigurationLog = config1 }
                }
            });
        
        _bonusAllocationServiceMock.Setup(mock => mock.UpdateAsync(It.IsAny<BonusAllocation>(),
                It.IsAny<List<BonusAllocationUpdateRequest>>(), true,It.IsAny<CancellationToken>()))
            .ReturnsAsync(new BonusAllocationUpdateResult()
            {
                IsSuccess = true,
            });

        var commissionEvent = new FuturesCommission()
        {
            AmountInUsd = 3,
            AmountInUserCurrency = 3,
            CommissionId = 300,
            CreationDate = DateTime.UtcNow,
            Type = ECommissionType.Plus500TradingCommission
        };

        var futuresUserRoleCommissions = new FuturesUserRoleCommissions()
        {
            Commissions = new[] { commissionEvent },
            UserRoleId = allocation1.UserRoleId,
            TradeId = 1235
        };

        // Act
        var result = await _futuresCommissionHandler.HandleCommissionEventAsync(futuresUserRoleCommissions);
        
        //assert
        _bonusAllocationServiceMock.Verify(mock => mock.UpdateAsync(allocation2, It.Is<List<BonusAllocationUpdateRequest>>(
            modifiedAllocations =>
                modifiedAllocations.Any(modifiedAllocation => modifiedAllocation.ModifiedAllocation.BonusAllocationId == allocation2.BonusAllocationId &&
                                                              modifiedAllocation.ModifiedAllocation.RemainingAmountInUserCurrency == 2 &&
                                                              modifiedAllocation.ModifiedAllocation.Status == EBonusAllocationStatus.PartiallyUsed &&
                                                              modifiedAllocation.TriggerId == commissionEvent.CommissionId)), true,It.IsAny<CancellationToken>()),Times.Once);
        Assert.IsFalse(result.ShouldRetry);
        
        _eventsPublisherMock.Verify(mock => mock.PublishAllocationSummaryAsync(It.IsAny<long>(), It.IsAny<BonusTypeSummary>(), It.IsAny<CancellationToken>()), Times.Once);
        _eventsPublisherMock.Verify(mock => mock.PublishBonusAllocationChange(It.Is<BonusAllocation>(ba => ba.BonusAllocationId == allocation2.BonusAllocationId), EBonusType.CommissionCredit, EProductType.Futures, It.IsAny<CancellationToken>()), Times.Never);
        _eventsPublisherMock.Verify(mock => mock.PublishBonusAllocationChange(It.Is<BonusAllocation>(ba => ba.BonusAllocationId == allocation1.BonusAllocationId), EBonusType.CommissionCredit, EProductType.Futures, It.IsAny<CancellationToken>()), Times.Never);
        _eventsPublisherMock.Verify(mock => mock.PublishCommissionRefundAsync(It.Is<BonusAllocation>(allocation => allocation.UserRoleId == allocation2.UserRoleId), commissionEvent.AmountInUserCurrency, EProductType.Futures, futuresUserRoleCommissions.TradeId, It.IsAny<CancellationToken>()), Times.Once);
    }
    
     [TestMethod] 
    public async Task HandleCommissionEventAsync_MultipleBonusesMultipleCommissionsTest()
    {
        // Arrange
        var config1 = new BonusConfigurationLog()
        {
            Name = "Config1",
            BonusConfigurationId = 2,
            Revision = 1,
            BonusAmountInUsd = 10,
            EventType = EBonusEventType.InitialDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 1,
            TimeToLiveDays = 20,
            BonusType = EBonusType.CommissionCredit
        };

        var config2 = new BonusConfigurationLog()
        {
            Name = "Config2",
            BonusConfigurationId = 3,
            Revision = 1,
            BonusAmountInUsd = 5,
            EventType = EBonusEventType.OngoingDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 1,
            TimeToLiveDays = 15,
            BonusType = EBonusType.CommissionCredit
        };

        var allocation1 = new BonusAllocation()
        {
            BonusConfigurationId = config1.BonusConfigurationId,
            Revision = config1.Revision,
            UserRoleId = 12,
            RemainingAmountInUserCurrency = 10,
            CreationDate = DateTime.UtcNow.AddDays(-10),
            BonusAllocationId = 101,
            Status = EBonusAllocationStatus.Allocated,
            ExpiryDate = DateTime.UtcNow.AddDays(config1.TimeToLiveDays.Value)
        };

        var allocation2 = new BonusAllocation()
        {
            BonusConfigurationId = config2.BonusConfigurationId,
            Revision = config2.Revision,
            UserRoleId = 12,
            RemainingAmountInUserCurrency = 5,
            CreationDate = DateTime.UtcNow.AddDays(-5),
            BonusAllocationId = 102,
            Status = EBonusAllocationStatus.Allocated,
            ExpiryDate = DateTime.UtcNow.AddDays(config2.TimeToLiveDays.Value)
        };

        _bonusAllocationServiceMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusAllocationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 2,
                Records = new List<BonusAllocationBundle>
                {
                    new() { BonusAllocation = allocation2, BonusConfigurationLog = config2 },
                    new() { BonusAllocation = allocation1, BonusConfigurationLog = config1 }
                }
            });
        
        _bonusAllocationServiceMock.Setup(mock => mock.UpdateAsync(It.IsAny<BonusAllocation>(),
                It.IsAny<List<BonusAllocationUpdateRequest>>(), true,It.IsAny<CancellationToken>()))
            .ReturnsAsync(new BonusAllocationUpdateResult()
            {
                IsSuccess = true,
            });

        var commissionEvent1 = new FuturesCommission()
        {
            AmountInUsd = 3,
            AmountInUserCurrency = 3,
            CommissionId = 300,
            CreationDate = DateTime.UtcNow,
            Type = ECommissionType.Plus500TradingCommission
        };
        var commissionEvent2 = new FuturesCommission()
        {
            AmountInUsd = 7,
            AmountInUserCurrency = 7,
            CommissionId = 301,
            CreationDate = DateTime.UtcNow,
            Type = ECommissionType.Plus500TradingCommission
        };
        var futuresUserRoleCommissions = new FuturesUserRoleCommissions()
        {
            Commissions = new[] { commissionEvent1, commissionEvent2 },
            UserRoleId = allocation1.UserRoleId,
            TradeId = 1235
        };

        // Act
        var result = await _futuresCommissionHandler.HandleCommissionEventAsync(futuresUserRoleCommissions);
        
        //assert
        _bonusAllocationServiceMock.Verify(mock => mock.UpdateAsync(allocation2, It.Is<List<BonusAllocationUpdateRequest>>(
            modifiedAllocations =>
                modifiedAllocations.Any(modifiedAllocation => modifiedAllocation.ModifiedAllocation.BonusAllocationId == allocation2.BonusAllocationId &&
                                                              modifiedAllocation.ModifiedAllocation.RemainingAmountInUserCurrency == 0 &&
                                                              modifiedAllocation.ModifiedAllocation.Status == EBonusAllocationStatus.Fulfilled &&
                                                              modifiedAllocation.TriggerId == commissionEvent2.CommissionId)), false,It.IsAny<CancellationToken>()),Times.Once);
        _bonusAllocationServiceMock.Verify(mock => mock.UpdateAsync(allocation1, It.Is<List<BonusAllocationUpdateRequest>>(
            modifiedAllocations =>
                modifiedAllocations.Any(modifiedAllocation => modifiedAllocation.ModifiedAllocation.BonusAllocationId == allocation1.BonusAllocationId &&
                                                              modifiedAllocation.ModifiedAllocation.RemainingAmountInUserCurrency == 5 &&
                                                              modifiedAllocation.ModifiedAllocation.Status == EBonusAllocationStatus.PartiallyUsed &&
                                                              modifiedAllocation.TriggerId == commissionEvent2.CommissionId)), true,It.IsAny<CancellationToken>()),Times.Once);
        Assert.IsFalse(result.ShouldRetry);
        
        _eventsPublisherMock.Verify(mock => mock.PublishAllocationSummaryAsync(It.IsAny<long>(), It.IsAny<BonusTypeSummary>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
        _eventsPublisherMock.Verify(mock => mock.PublishBonusAllocationChange(It.Is<BonusAllocation>(ba => ba.BonusAllocationId == allocation2.BonusAllocationId), EBonusType.CommissionCredit, EProductType.Futures, It.IsAny<CancellationToken>()), Times.Once);
        _eventsPublisherMock.Verify(mock => mock.PublishBonusAllocationChange(It.Is<BonusAllocation>(ba => ba.BonusAllocationId == allocation1.BonusAllocationId), EBonusType.CommissionCredit, EProductType.Futures, It.IsAny<CancellationToken>()), Times.Never);
    }
    
         [TestMethod] 
    public async Task HandleCommissionEventAsync_PartialCommissionAcrossMultipleBonusesTest()
    {
        // Arrange
        var config1 = new BonusConfigurationLog()
        {
            Name = "Config1",
            BonusConfigurationId = 2,
            Revision = 1,
            BonusAmountInUsd = 10,
            EventType = EBonusEventType.InitialDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 1,
            TimeToLiveDays = 20,
            BonusType = EBonusType.CommissionCredit
        };

        var config2 = new BonusConfigurationLog()
        {
            Name = "Config2",
            BonusConfigurationId = 3,
            Revision = 1,
            BonusAmountInUsd = 5,
            EventType = EBonusEventType.OngoingDeposit,
            IsEnabled = true,
            MinDepositAmountInUsd = 1,
            TimeToLiveDays = 15,
            BonusType = EBonusType.CommissionCredit
        };

        var allocation1 = new BonusAllocation()
        {
            BonusConfigurationId = config1.BonusConfigurationId,
            Revision = config1.Revision,
            UserRoleId = 12,
            RemainingAmountInUserCurrency = 10,
            CreationDate = DateTime.UtcNow.AddDays(-10),
            BonusAllocationId = 101,
            Status = EBonusAllocationStatus.Allocated,
            ExpiryDate = DateTime.UtcNow.AddDays(config1.TimeToLiveDays.Value)
        };

        var allocation2 = new BonusAllocation()
        {
            BonusConfigurationId = config2.BonusConfigurationId,
            Revision = config2.Revision,
            UserRoleId = 12,
            RemainingAmountInUserCurrency = 5,
            CreationDate = DateTime.UtcNow.AddDays(-5),
            BonusAllocationId = 102,
            Status = EBonusAllocationStatus.Allocated,
            ExpiryDate = DateTime.UtcNow.AddDays(config2.TimeToLiveDays.Value)
        };

        _bonusAllocationServiceMock.Setup(mock => mock.GetFilteredAsync(It.IsAny<GetBonusAllocationsFilteredRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GetBonusAllocationsFilteredResult
            {
                IsSuccess = true,
                TotalRecords = 2,
                Records = new List<BonusAllocationBundle>
                {
                    new() { BonusAllocation = allocation2, BonusConfigurationLog = config2 },
                    new() { BonusAllocation = allocation1, BonusConfigurationLog = config1 }
                }
            });
        
        _bonusAllocationServiceMock.Setup(mock => mock.UpdateAsync(It.IsAny<BonusAllocation>(),
                It.IsAny<List<BonusAllocationUpdateRequest>>(), true,It.IsAny<CancellationToken>()))
            .ReturnsAsync(new BonusAllocationUpdateResult()
            {
                IsSuccess = true,
            });

        var commissionEvent = new FuturesCommission()
        {
            AmountInUsd = 3,
            AmountInUserCurrency = 100,
            CommissionId = 300,
            CreationDate = DateTime.UtcNow,
            Type = ECommissionType.Plus500TradingCommission
        };
      
        var futuresUserRoleCommissions = new FuturesUserRoleCommissions()
        {
            Commissions = new[] { commissionEvent },
            UserRoleId = allocation1.UserRoleId,
            TradeId = 1235
        };

        // Act
        var result = await _futuresCommissionHandler.HandleCommissionEventAsync(futuresUserRoleCommissions);
        
        //assert
        _bonusAllocationServiceMock.Verify(mock => mock.UpdateAsync(allocation2, It.Is<List<BonusAllocationUpdateRequest>>(
            modifiedAllocations =>
                modifiedAllocations.Any(modifiedAllocation => modifiedAllocation.ModifiedAllocation.BonusAllocationId == allocation2.BonusAllocationId &&
                                                              modifiedAllocation.ModifiedAllocation.RemainingAmountInUserCurrency == 0 &&
                                                              modifiedAllocation.ModifiedAllocation.Status == EBonusAllocationStatus.Fulfilled &&
                                                              modifiedAllocation.TriggerId == commissionEvent.CommissionId)), false,It.IsAny<CancellationToken>()),Times.Once);
        _bonusAllocationServiceMock.Verify(mock => mock.UpdateAsync(allocation1, It.Is<List<BonusAllocationUpdateRequest>>(
            modifiedAllocations =>
                modifiedAllocations.Any(modifiedAllocation => modifiedAllocation.ModifiedAllocation.BonusAllocationId == allocation1.BonusAllocationId &&
                                                              modifiedAllocation.ModifiedAllocation.RemainingAmountInUserCurrency == 0 &&
                                                              modifiedAllocation.ModifiedAllocation.Status == EBonusAllocationStatus.Fulfilled &&
                                                              modifiedAllocation.TriggerId == commissionEvent.CommissionId)), true,It.IsAny<CancellationToken>()),Times.Once);
        Assert.IsFalse(result.ShouldRetry);
        _eventsPublisherMock.Verify(mock => mock.PublishAllocationSummaryAsync(It.IsAny<long>(), It.IsAny<BonusTypeSummary>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
        _eventsPublisherMock.Verify(mock => mock.PublishBonusAllocationChange(It.Is<BonusAllocation>(ba => ba.BonusAllocationId == allocation2.BonusAllocationId), EBonusType.CommissionCredit, EProductType.Futures, It.IsAny<CancellationToken>()), Times.Once);
        _eventsPublisherMock.Verify(mock => mock.PublishBonusAllocationChange(It.Is<BonusAllocation>(ba => ba.BonusAllocationId == allocation1.BonusAllocationId), EBonusType.CommissionCredit, EProductType.Futures, It.IsAny<CancellationToken>()), Times.Once);

    }
}
