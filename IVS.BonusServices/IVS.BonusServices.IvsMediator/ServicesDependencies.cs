using System;
using System.Linq;
using System.Threading;
using System.Web.Http;
using System.Web.Mvc;
using IVS.BLL.Common;
using IVS.BLL.CurrencyConversion;
using IVS.BLL.MoneyFormat;
using IVS.BonusServices.IvsMediator.Common;
using IVS.Common.Config;
using IVS.Logging;
using LinqKit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using IVS.BonusServices.IvsMediator.Services;
using IVS.Infrastructure.Rabbit;
using IVS.Infrastructure.Rabbit.Abstractions;
using IVS.Infrastructure.Tracing.Net;
using IVS.Infrastructure.ConfigStore.Consul;
using IVS.BLL.Services;
using IVS.BonusServices.IvsMediator.Configuration;
using IVS.BonusServices.IvsMediator.Currencies;
using IVS.CurrenciesService.Client;
using IVS.CurrenciesService.Client.Internal;
using IVS.Infrastructure.ConfigStore.Abstractions.Store;
using IVS.Infrastructure.ServiceDiscovery;

namespace IVS.BonusServices.IvsMediator
{
    public static class ServicesDependencies
    {
        public static void Start(HttpConfiguration configuration)
        {
            var services = new ServiceCollection();
            RegisterServices(services);
            RegisterControllers(services);
            var serviceProvider = services.BuildServiceProvider();
            DependencyResolver.SetResolver(new MvcDependencyResolver(serviceProvider)); //Sets the MVC Dependency Resolver 
            configuration.DependencyResolver = new WebApiDependencyResolver(serviceProvider);
            InitializeRabbit();

            DependencyResolver.Current.GetServices<IHostedService>().ForEach(service => service.StartAsync(CancellationToken.None).Wait());
        }

        public static void Stop()
        {
            DependencyResolver.Current.GetServices(typeof(IHostedService))
                .Cast<IHostedService>()
                .Reverse().ForEach(service => service.StopAsync(CancellationToken.None).Wait());
        }

        private static void RegisterServices(IServiceCollection services)
        {
            services.AddLogging(loggingBuilder =>
            {
                loggingBuilder.Configure(options =>
                {
                    options.ActivityTrackingOptions = ActivityTrackingOptions.SpanId
                                                      | ActivityTrackingOptions.TraceId;
                });
                loggingBuilder.AddProvider(new XLoggerProvider(BLLConfig.GetConfig().IdentityName, includeScopes: true));
            });
            services.AddSingleton<IHostEnvironment>(_ => new HackHostingEnvironment());

            ConfigStoreProvider.Initialize(CommonConfig.GetConfig().Environment.ToString(), BllLoggerFactory.Instance);
            ServiceProvider<IConfigStore>.Register(ConfigStoreProvider.ConfigStore);

            services.AddSingleton(ConfigStoreProvider.ConfigStore);

            services.AddTracing(options =>
            {
                options.IdentityName = BLLConfig.GetConfig().IdentityName;
                options.IdentityNamespace = "IVS.BonusesServices.IVSMediator";
                options.Version = BLLConfig.GetConfig().Version;
                options.ConfigStoreKey = ConfigStoreKeys.TracingSampling;
            });

            services.AddSingleton(sp => ApiMapper.GetMapper());
            services.AddSingleton<IBonusNotificationApiBuilder, BonusNotificationApiBuilder>();
            services.AddSingleton<IIvsNotificationServiceClient, IvsNotificationServiceClient>();
            services.AddHostedService<IvsNotificationServiceClient>(sp =>
                sp.GetService<IIvsNotificationServiceClient>() as IvsNotificationServiceClient);
            services.AddSingleton<INotificationProcessor, NotificationProcessor>();
            services.AddSingleton<ICurrencyConverter, CurrencyConverterProxy>();
            services.AddSingleton<IRabbitClient>(_ => RabbitClient.Instance);
            
            var currenciesServiceClient = CurrenciesServiceClientFactory.Create(ServiceDiscoveryClient.Instance,
                BllLoggerFactory.Instance, new RestClientOptions(),
                (IVS.Enums.EEnvironment) CommonConfig.GetConfig().Environment);
            currenciesServiceClient.Init();
            MoneyFormatter.SetMoneyFormatter(MoneyFormatProxy.Instance);
            CurrencyConverter.SetCurrencyConverter(CurrencyConverterProxy.GetInstance());
                
            services.AddSingleton<ICfdBonusService, CfdBonusService>();
            services.AddSingleton<IMoneyFormat, MoneyFormatProxy>();
        }

        private static void RegisterControllers(IServiceCollection services)
        {
            var controllersTypes = typeof(WebApiApplication).Assembly.GetExportedTypes()
                .Where(t => t.IsSubclassOf(typeof(ApiController)) || t.IsSubclassOf(typeof(System.Web.Mvc.Controller)));

            foreach (var controllersType in controllersTypes)
            {
                services.AddTransient(controllersType);
            }
        }
        
        private static void InitializeRabbit()
        {
            var loggerFactory = DependencyResolver.Current.GetService<ILoggerFactory>();
            var hostEnvironment = DependencyResolver.Current.GetService<IHostEnvironment>();
            try
            {
                RabbitClient.Instance.Initialize(loggerFactory, hostEnvironment.EnvironmentName, hostEnvironment.ApplicationName);
            }
            catch (Exception e)
            {
                loggerFactory.CreateLogger(nameof(ServicesDependencies)).LogError(e, "Failed to initialize Rabbit Client");
            }
        }
    }

    public class HackHostingEnvironment : IHostEnvironment
    {
        public string EnvironmentName
        {
            get
            {
                switch (CommonConfig.GetConfig().Environment)
                {
                    case EEnvironment.Dev:
                        return "Development";                   
                    case EEnvironment.QA:
                        return "QA";
                    case EEnvironment.Production:
                        return "Production";
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
            set => throw new NotImplementedException();
        }

        public string ApplicationName
        {
            get => BLLConfig.GetConfig().IdentityName;
            set => throw new NotImplementedException();
        }

        public string ContentRootPath { get; set; }
        public IFileProvider ContentRootFileProvider { get; set; }
    }

}
