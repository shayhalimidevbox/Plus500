using IVS.BonusServices.BonusService.Client.ClientApi.Events;
using System;
using System.Threading;
using System.Threading.Tasks;
using IVS.Enums;
using IVS.Infrastructure.Rabbit.Abstractions;
using IVS.Infrastructure.Rabbit.Abstractions.Options;
using IVS.Infrastructure.Rabbit.Consumer;
using Microsoft.Extensions.Options;

namespace IVS.BonusServices.BonusService.Client.ClientApi;

public interface IBonusServiceEventsClient : IDisposable
{
    Task StartConsuming(CancellationToken cancellationToken);
    void SubscribeBonusSummaryUpdateEvent(Func<BonusSummaryUpdateEvent, Task> handler);
    void SubscribeBonusEligibilityUpdateEvent(Func<BonusEligibilityUpdateEvent, Task> handler);
    void SubscribeBonusCommissionRefundEvent(Func<BonusCommissionRefundEvent, Task> handler);
    void SubscribeBonusAllocationUpdateEvent(Func<BonusAllocationUpdateEvent, Task> handler);
}

public class BonusServiceEventsClient : IBonusServiceEventsClient
{
    public const string ExchangeName = "IVS.BonusService.Events";
    private readonly IRabbitConsumer _consumer;

    public async Task StartConsuming(CancellationToken cancellationToken)
    {
        await _consumer.StartConsuming(cancellationToken).ConfigureAwait(false);
    }

    public BonusServiceEventsClient(IRabbitClient rabbitClient, IOptions<BonusServiceEventsClientOptions> clientOptions)
    {
        _consumer = rabbitClient.ConsumerFactory.CreateConsumer(ERabbitCluster.Default, options =>
        {
            options.ExchangeName = ExchangeName;
            options.QueueName = clientOptions.Value.QueueName;
            options.AutoDeleteQueue = clientOptions.Value.AutoDeleteQueue;
        });
    }

    public void Dispose()
    {
        _consumer.Dispose();
    }

    public void SubscribeBonusSummaryUpdateEvent(Func<BonusSummaryUpdateEvent, Task> handler)
    {
        _consumer.Subscribe<BonusSummaryUpdateEvent>(async (arg, _) =>
        {
            await handler(arg);
            return EDeliveryResult.Ack;
        });
    }

    public void SubscribeBonusEligibilityUpdateEvent(Func<BonusEligibilityUpdateEvent, Task> handler)
    {
        _consumer.Subscribe<BonusEligibilityUpdateEvent>(async (arg, _) =>
        {
            await handler(arg);
            return EDeliveryResult.Ack;
        });
    }

    public void SubscribeBonusCommissionRefundEvent(Func<BonusCommissionRefundEvent, Task> handler)
    {
        _consumer.Subscribe<BonusCommissionRefundEvent>(BonusCommissionRefundEventExtensions.GetRoutingKeyForProduct(EProductType.Futures),
            async (arg, _) =>
            {
                try
                {
                    await handler(arg);
                }
                catch (Exception)
                {
                    return EDeliveryResult.Nack;
                }
                return EDeliveryResult.Ack;
            });
    }

    public void SubscribeBonusAllocationUpdateEvent(Func<BonusAllocationUpdateEvent, Task> handler)
    {
        _consumer.Subscribe<BonusAllocationUpdateEvent>(BonusAllocationUpdateEventExtensions.GetRoutingKeyForProduct(EProductType.Futures),
            async (arg, _) =>
            {
                try
                {
                    await handler(arg);
                }
                catch (Exception)
                {
                    return EDeliveryResult.Nack;
                }
                return EDeliveryResult.Ack;
            });
    }
}

public class BonusServiceEventsClientOptions
{
    public const string SectionName = "BonusServiceEventsClient";
    public string QueueName { get; set; }
    public bool AutoDeleteQueue { get; set; }
}