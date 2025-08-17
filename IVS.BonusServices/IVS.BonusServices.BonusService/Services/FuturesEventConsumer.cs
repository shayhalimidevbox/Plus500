using AutoMapper;
using IVS.BonusServices.BonusService.Configuration;
using IVS.BonusServices.BonusService.Model;
using IVS.BonusServices.BonusService.Services.Futures;
using IVS.FuturesTradingServices.FuturesTradingService.Client.Api.Trade.Commissions;
using IVS.Infrastructure.Rabbit.Abstractions;
using IVS.Infrastructure.Rabbit.Abstractions.Options;
using IVS.Infrastructure.Rabbit.Consumer;
using IVS.Logging;
using Microsoft.Extensions.Options;

namespace IVS.BonusServices.BonusService.Services;

public sealed class FuturesEventConsumer : BaseEventsConsumer
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IMapper _mapper;
    private readonly FuturesServiceConfigurationOptions _futuresServiceConfigurationOptions;
    private readonly IWebHostEnvironment _hostingEnvironment;

    public FuturesEventConsumer(
        IRabbitClient rabbitClient,
        IOptions<FuturesServiceConfigurationOptions> futuresServiceConfigurationOptions,
        IMapper mapper,
        ILogger<FuturesEventConsumer> logger, IServiceProvider serviceProvider, IWebHostEnvironment hostingEnvironment) : base(rabbitClient, logger)
    {
        _futuresServiceConfigurationOptions = futuresServiceConfigurationOptions.Value;
        _mapper = mapper;
        _serviceProvider = serviceProvider;
        _hostingEnvironment = hostingEnvironment;
    }

    protected override ERabbitCluster RabbitCluster => ERabbitCluster.Default;
    protected override void ConsumerOptionsCustomizer(RabbitConsumerOptions options)
    {
        options.ExchangeName = _futuresServiceConfigurationOptions.ExchangeName;
        options.QueueName = _futuresServiceConfigurationOptions.QueueName;
        options.MaximumMessagesLimit = _futuresServiceConfigurationOptions.MaximumMessagesLimit;
        options.AutoDeleteQueue = _futuresServiceConfigurationOptions.AutoDeleteQueue;
        options.ConcurrencyProcessing = _futuresServiceConfigurationOptions.ConcurrencyProcessing;
        options.PrefetchCount = 20;
    }

    protected override void SubscribeConsumers()
    {
        SubscribeConsumer<UserRoleCommissionsApi>(HandleCommissionEvent);
    }

    private async Task<EDeliveryResult> HandleCommissionEvent(UserRoleCommissionsApi userRoleCommissionsApi, DeliveredMessageArgs arg2)
    {
        try
        {
            var futuresUserRoleCommissions = _mapper.Map<FuturesUserRoleCommissions>(userRoleCommissionsApi);
            using var scope = _serviceProvider.CreateScope();
            var result = await scope.ServiceProvider.GetRequiredService<IFuturesCommissionHandler>()
                .HandleCommissionEventAsync(futuresUserRoleCommissions);
            if (result.ShouldRetry)
            {
                return EDeliveryResult.Nack;
            }
        }
        catch (Exception ex)
        {
            Logger.Error(StructuredLog.Message("Failed to handle futures commission event")
                .AddUserRoleId(userRoleCommissionsApi.UserRoleId)
                .AddException(ex));
        }
        return EDeliveryResult.Ack;
    }
}
