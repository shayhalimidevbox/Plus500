using System;
using IVS.Infrastructure.ServiceDiscovery.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Refit;

namespace IVS.BonusServices.IvsMediator.Client.ClientApi
{
    public static class IvsMediatorClientExtensions
    {
        public static void AddIvsMediatorServiceClient(this IServiceCollection collection)
        {
            collection.AddHttpClient(nameof(IIvsMediatorServiceClient), (provider, client) =>
            {
                var serviceDiscoveryClient = provider.GetRequiredService<IServiceDiscoveryClient>();
                var bonusMediatorUrl = serviceDiscoveryClient.DiscoverService(EServiceDiscoveryName.BonusMediator).Result.ServiceAddress;
                client.BaseAddress = bonusMediatorUrl;
                client.Timeout = TimeSpan.FromSeconds(2);
            });
            collection.AddRefitClient<IIvsMediatorServiceClientRefit>(new RefitSettings
                {
                    ContentSerializer = new NewtonsoftJsonContentSerializer(new JsonSerializerSettings
                    {
                        TypeNameHandling = TypeNameHandling.Auto,
                        
                    })
                })
                .ConfigureHttpClient((provider, client) =>
                {
                    var serviceDiscoveryClient = provider.GetRequiredService<IServiceDiscoveryClient>();
                    var bonusMediatorUrl = serviceDiscoveryClient.DiscoverService(EServiceDiscoveryName.BonusMediator).Result.ServiceAddress;
                    client.BaseAddress = bonusMediatorUrl;
                });
            collection.AddTransient<IIvsMediatorServiceClient, IvsMediatorServiceClient>();
        }

    }
}
