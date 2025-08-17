using IVS.BonusServices.BonusService.Clients;
using IVS.BonusServices.BonusService.Repositories;
using IVS.BonusServices.BonusService.ScheduledTasks;
using IVS.BonusServices.BonusService.Services;
using IVS.BonusServices.BonusService.Services.Expiry;
using IVS.BonusServices.BonusService.Services.Futures;
using IVS.BonusServices.BonusService.Services.Monitor;
using IVS.FuturesTradingServices.FuturesTradingService.Client;
using IVS.Infrastructure.ServiceDiscovery;
using IVS.Infrastructure.ServiceDiscovery.Abstractions;
using IVS.Web.CashierService.Client;

namespace IVS.BonusServices.BonusService;

public static class BonusServiceExtensions
{
    public static void AddServices(this IServiceCollection collection)
    {
        collection.AddHostedService<FuturesEventConsumer>();
        collection.AddHostedService<CashierEventConsumer>();
        collection.AddSingleton<IEventsPublisher, EventsPublisher>();
        collection.AddSingleton<IBonusAllocationHedgeRepositoryAccessor, BonusAllocationHedgeRepositoryAccessor>();
        collection.AddHostedService(sp => sp.GetRequiredService<IEventsPublisher>());
        collection.AddSingleton<IBonusAllocationHedge, BonusAllocationHedge>();
        collection.AddHostedService(sp => sp.GetRequiredService<IBonusAllocationHedge>());
        collection.AddTransient<IBonusConfigurationService, BonusConfigurationService>();
        collection.AddTransient<ICfdBonusInfoService, CfdBonusInfoService>();
        collection.AddTransient<IBonusConfigurationRepository, BonusConfigurationRepository>();
        collection.AddTransient<IBonusAllocationService, BonusAllocationService>();
        collection.AddTransient<IBonusAllocationRepository, BonusAllocationRepository>();
        collection.AddTransient<IFuturesCommissionHandler, FuturesCommissionHandler>();
        collection.AddTransient<IFuturesDepositHandler, FuturesDepositHandler>();
        collection.AddTransient<IBonusSummaryProcessor, BonusSummaryProcessor>();
        collection.AddTransient<IInitialDepositBonusAllocationProcessor, InitialDepositBonusAllocationProcessor>();
        collection.AddTransient<IOngoingBonusAllocationProcessor, OngoingBonusAllocationProcessor>();
        collection.AddTransient<IOngoingBonusAllocationValidator, OngoingBonusAllocationValidator>();
        collection.AddTransient<ICashBonusAllocationProcessor, CashBonusAllocationProcessor>();
        collection.AddTransient<IHealthProcessor, HealthProcessor>();
        collection.AddTransient<ITaskRunRepository, TaskRunRepository>();
        collection.AddTransient<IAllocationExpiryIterationProcessor, AllocationExpiryIterationProcessor>();
        collection.AddTransient<IBonusUsageMonitorProcessor, BonusUsageMonitorProcessor>();
        collection.AddTransient<IAllocationPreExpiryIterationProcessor, AllocationPreExpiryIterationProcessor>();
        collection.AddTransient<IHedgeAllocationMonitorIteration, HedgeAllocationMonitorIteration>();
        collection.AddTransient<IBonusConfigurationService, BonusConfigurationService>();
        collection.AddTransient<IBonusConfigurationRepository, BonusConfigurationRepository>();
        collection.AddTransient<INotificationProcessor, NotificationProcessor>();
        collection.AddHttpClient<ICashierServiceClient, CashierServiceClient>(
            (sp, httpClient) =>
            {
                var serviceDiscoveryClient = sp.GetRequiredService<IServiceDiscoveryClient>();
                var userManageUrl = serviceDiscoveryClient.DiscoverService(EServiceDiscoveryName.Cashier).Result.ServiceAddress;
                httpClient.BaseAddress = userManageUrl;
            }
        );
        collection.AddTransient<ITaskRunRegistry, TaskRunRegistry>();
        collection.AddTransient<IBonusConfigurationRequestValidator, BonusConfigurationRequestValidator>();
        collection.AddHttpClient<IIvsUserManagementClient, IvsUserManagementClient>(
            (sp, httpClient) =>
            {
                var serviceDiscoveryClient = sp.GetRequiredService<IServiceDiscoveryClient>();
                var userManageUrl = serviceDiscoveryClient.DiscoverService(EServiceDiscoveryName.UserManagement).Result.ServiceAddress;
                httpClient.BaseAddress = userManageUrl;
            }
        );
        collection.AddSingleton<IFuturesTradingServiceClient>(sp =>
        {
            var serviceDiscoveryClient = sp.GetRequiredService<IServiceDiscoveryClient>();
            var futuresTradingServiceUrl = serviceDiscoveryClient.DiscoverService(EServiceDiscoveryName.FuturesTrading).Result.ServiceAddress;
            var clientOption = new FuturesTradingServiceClientOptions
            {
                FuturesTradingServiceUrl = futuresTradingServiceUrl.ToString()
            };
            return new FuturesTradingServiceClient(clientOption);
        });
    }
}