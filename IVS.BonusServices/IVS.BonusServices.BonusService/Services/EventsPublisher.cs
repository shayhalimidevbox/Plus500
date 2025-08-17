using AutoMapper;
using IVS.BonusServices.BonusService.Client.ClientApi;
using IVS.BonusServices.BonusService.Client.ClientApi.Allocation;
using IVS.BonusServices.BonusService.Client.ClientApi.Events;
using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.BonusServices.BonusService.Model.Configuration;
using IVS.Enums;
using IVS.Infrastructure.Rabbit.Abstractions;
using IVS.Infrastructure.Rabbit.Abstractions.Options;
using IVS.Infrastructure.Rabbit.Abstractions.Publisher;
using IVS.Logging;
using ExchangeType = IVS.Infrastructure.Rabbit.Abstractions.Options.ExchangeType;

namespace IVS.BonusServices.BonusService.Services;

public interface IEventsPublisher : IHostedService
{
    Task PublishAllocationSummaryAsync(long userRoleId, BonusTypeSummary bonusTypeSummary, CancellationToken token);
    Task PublishEligibleBonusAsync(long userRoleId, List<EBonusType> eligibleBonusTypes, CancellationToken token);
    Task PublishBonusAllocationChange(BonusAllocation allocation, EBonusType bonusType, EProductType productType, CancellationToken token);
    Task PublishCommissionRefundAsync(BonusAllocation allocation, decimal amountInUserCurrency, EProductType productType,
        long commissionId, CancellationToken token);
    Task PublishBonusConfigurationChange(BonusConfiguration bonusConfiguration, CancellationToken token);
}

public class EventsPublisher : IEventsPublisher
{
    private readonly IRabbitPublisher _publisher;
    private readonly IMapper _mapper;
    private readonly ILogger<EventsPublisher> _logger;

    public EventsPublisher(IRabbitClient rabbitClient,
        IMapper mapper,ILogger<EventsPublisher> logger)
    {
        _publisher = rabbitClient.PublisherFactory.CreatePublisher(ERabbitCluster.Default, options =>
        {
            options.ExchangeName = BonusServiceEventsClient.ExchangeName;
            options.ExchangeType = ExchangeType.Topic;
        });
        _mapper = mapper;
        _logger = logger;
    }

    public async Task PublishAllocationSummaryAsync(long userRoleId, BonusTypeSummary bonusTypeSummary, CancellationToken token)
    {
        await _publisher.Publish(new BonusSummaryUpdateEvent()
        {
            UserRoleId = userRoleId,
            BonusTypeSummary = _mapper.Map<BonusTypeSummaryApi>(bonusTypeSummary)
        }, null, token);
    }

    public async Task PublishEligibleBonusAsync(long userRoleId, List<EBonusType> eligibleBonusTypes, CancellationToken token)
    {
        await _publisher.Publish(new BonusEligibilityUpdateEvent()
        {
            UserRoleId = userRoleId,
            EligibleBonusTypes = eligibleBonusTypes
        }, null, token);
    }

    /// <summary>
    /// This should be called upon new allocation or when 
    /// </summary>
    public async Task PublishBonusAllocationChange(BonusAllocation allocation, EBonusType bonusType, EProductType productType, CancellationToken token)
    {
        if (allocation.Status == EBonusAllocationStatus.PartiallyUsed)
        {
            throw new ArgumentException($"Shouldn't be called with allocation status {allocation.Status}");
        }
        await _publisher.Publish(new BonusAllocationUpdateEvent
        {
            UserRoleId = allocation.UserRoleId,
            AllocationId = allocation.BonusAllocationId,
            BonusAmount = allocation.BonusAmountInUserCurrency,
            RemainingAmount = allocation.RemainingAmountInUserCurrency,
            BonusType = bonusType,
            BonusConfigurationId = allocation.BonusConfigurationId,
            IsAllocated = allocation.Status == EBonusAllocationStatus.Allocated,
            AllocationCreationDate = allocation.CreationDate
        }, new PublishMessageArgs()
        {
            OverrideRoutingKey = BonusAllocationUpdateEventExtensions.GetRoutingKeyForProduct(productType)
        }, token);
    }

    public async Task PublishBonusConfigurationChange(BonusConfiguration bonusConfiguration, CancellationToken token)
    {
        await _publisher.Publish(new BonusConfigurationUpdateEvent()
        {
            BonusConfigurationId = bonusConfiguration.BonusConfigurationId,
            MaxAllocationAmountInUsd = bonusConfiguration.MaxAllocationAmountInUsd
        }, null, token);
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _publisher.Connect(cancellationToken);
        }
        catch (Exception e)
        {
            _logger.Error(StructuredLog.Message($"failed on {nameof(StartAsync)}")
                .AddException(e));
            throw;
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        try
        {
            _publisher.Dispose();
        }
        catch (Exception e)
        {
            _logger.Error(StructuredLog.Message($"failed on {nameof(StopAsync)}")
                .AddException(e));
            throw;
        }
        return Task.CompletedTask;
    }
    
    public async Task PublishCommissionRefundAsync(BonusAllocation allocation, decimal amountInUserCurrency, EProductType productType,
        long tradeId, CancellationToken token)
    {
        await _publisher.Publish(new BonusCommissionRefundEvent
        {
            UserRoleId = allocation.UserRoleId,
            BonusAllocationId = allocation.BonusAllocationId,
            TradeId = tradeId,
            AmountInUserCurrency = amountInUserCurrency
        }, new PublishMessageArgs
        {
            OverrideRoutingKey = BonusCommissionRefundEventExtensions.GetRoutingKeyForProduct(productType)
        }, token);
    }
}