using IVS.Infrastructure.Rabbit.Abstractions;
using IVS.Infrastructure.Rabbit.Abstractions.Options;
using IVS.Infrastructure.Rabbit.Consumer;
using IVS.Logging;
using Polly;

namespace IVS.BonusServices.BonusService.Services;

public abstract class BaseEventsConsumer : BackgroundService
{
    protected readonly ILogger Logger;
    private IRabbitConsumer? _rabbitConsumer;
    private readonly IRabbitClient _rabbitClient;

    protected BaseEventsConsumer(
        IRabbitClient rabbitClient,
        ILogger logger)
    {
        _rabbitClient = rabbitClient;
        Logger = logger;
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await StopConsuming();
        await base.StopAsync(cancellationToken);
    }

    protected abstract ERabbitCluster RabbitCluster { get; }

    protected void SubscribeConsumer<T>(Func<T, DeliveredMessageArgs, Task<EDeliveryResult>> handler)
    {
        _rabbitConsumer!.Subscribe(handler);
    }
    protected void SubscribeConsumer<T>(string routingKey,Func<T, DeliveredMessageArgs, Task<EDeliveryResult>> handler)
    {
        _rabbitConsumer!.Subscribe(routingKey,handler);
    }

    internal virtual Task InitAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    protected sealed override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _rabbitConsumer = BuildRabbitConsumer(_rabbitClient);
        SubscribeConsumers();
        await InitAsync(stoppingToken);
        await Policy
            .Handle<Exception>()
            .WaitAndRetryForeverAsync(_ => TimeSpan.FromSeconds(10))
            .ExecuteAsync (async ct =>
            {
                try
                {
                    await _rabbitConsumer!.StartConsuming(ct);
                }
                catch (Exception e)
                {
                    Logger.LogError(StructuredLog
                        .RateLimit($"failed start {nameof(FuturesEventConsumer)}", 1, TimeSpan.FromMinutes(1))
                        .AddException(e));

                    throw;
                }
                return Task.CompletedTask;
            }, stoppingToken);
    }
    
    private IRabbitConsumer BuildRabbitConsumer(
        IRabbitClient rabbitClient)

    {
        return rabbitClient.ConsumerFactory.CreateConsumer(RabbitCluster,ConsumerOptionsCustomizer);
    }

    protected abstract void ConsumerOptionsCustomizer(RabbitConsumerOptions obj);

    protected abstract void SubscribeConsumers();


    private async Task StopConsuming()
    {
        try
        {
            await _rabbitConsumer?.StopConsuming()!;
        }
        catch (Exception ex)
        {
            Logger.LogError(StructuredLog.Message("Failed stopping rabbit consumers").AddException(ex));
        }
    }
}