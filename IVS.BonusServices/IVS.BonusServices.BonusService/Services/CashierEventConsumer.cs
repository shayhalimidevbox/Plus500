using AutoMapper;
using IVS.BonusServices.BonusService.Configuration;
using IVS.BonusServices.BonusService.Services.Futures;
using IVS.Enums;
using IVS.Infrastructure.Rabbit.Abstractions;
using IVS.Infrastructure.Rabbit.Abstractions.Options;
using IVS.Infrastructure.Rabbit.Consumer;
using IVS.Web.CashierService.Client.Events;
using Microsoft.Extensions.Options;
using DepositEvent = IVS.BonusServices.BonusService.Model.DepositEvent;

namespace IVS.BonusServices.BonusService.Services;

public sealed class CashierEventConsumer : BaseEventsConsumer
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IMapper _mapper;
    private readonly CashierServiceConfigurationOptions _cashierServiceConfigurationOptions;

    public CashierEventConsumer(
        IRabbitClient rabbitClient,
        IOptions<CashierServiceConfigurationOptions> futuresServiceConfigurationOptions,
        IServiceProvider serviceProvider,
        IMapper mapper,
        ILogger<CashierEventConsumer> logger) : base(rabbitClient, logger)
    {
        _serviceProvider = serviceProvider;
        _cashierServiceConfigurationOptions = futuresServiceConfigurationOptions.Value;
        _mapper = mapper;
    }

    protected override ERabbitCluster RabbitCluster => ERabbitCluster.Default;
    protected override void ConsumerOptionsCustomizer(RabbitConsumerOptions options)
    {
        options.ExchangeName = CashierEventDefinitions.EXCHANGE_NAME;
        options.QueueName = _cashierServiceConfigurationOptions.QueueName;
        options.MaximumMessagesLimit = _cashierServiceConfigurationOptions.MaximumMessagesLimit;
        options.AutoDeleteQueue = _cashierServiceConfigurationOptions.AutoDeleteQueue;
        options.ConcurrencyProcessing = _cashierServiceConfigurationOptions.ConcurrencyProcessing;
        options.PrefetchCount = 20;
    }

    protected override void SubscribeConsumers()
    {
        SubscribeConsumer<DepositEventApi>(
            new DepositEventApi().GetRoutingKeyForProduct(EProductType.Futures),
            HandleDepositEventAsync);
    }

    private async Task<EDeliveryResult> HandleDepositEventAsync(DepositEventApi depositEventApi, DeliveredMessageArgs arg)
    {
        var depositEvent = _mapper.Map<DepositEvent>(depositEventApi);
        try
        {
            switch (depositEvent.ProductType)
            {
                case EProductType.Futures:
                {
                    depositEvent.RegulationType = ERegulationType.CFTC;
                    using var scope = _serviceProvider.CreateScope();
                    await scope.ServiceProvider.GetRequiredService<IFuturesDepositHandler>().HandleDepositEventAsync(depositEvent);
                    break;
                }
                case EProductType.Invest:
                default:
                    break;
            }
            
            return EDeliveryResult.Ack;
        }
        catch
        {
            return EDeliveryResult.Nack;
        }
    }
}