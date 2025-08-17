using System;
using IVS.Infrastructure.ServiceDiscovery.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace IVS.BonusServices.BonusService.Client.ClientApi;

public static class IvsBonusServiceClientExtensions
{
    public static void AddIvsBonusServiceClient(this IServiceCollection collection)
    {
            collection.AddHttpClient<IBonusServiceClient, BonusServiceClient>((provider, client) =>
            {
                client.BaseAddress = new Uri(provider
                    .GetRequiredService<IOptions<IvsBonusServiceClientOptions>>().Value
                    .IvsBonusServiceUrl);
            });
        }

    public static void AddIvsBonusServiceClientWithServiceDiscovery(this IServiceCollection collection)
    {
            collection.AddHttpClient<IBonusServiceClient, BonusServiceClient>((provider, client) =>
            {
                var serviceDiscoveryClient = provider.GetRequiredService<IServiceDiscoveryClient>();
                var ivsBonusServiceUrl = serviceDiscoveryClient.DiscoverService(EServiceDiscoveryName.Bonus).Result.ServiceAddress;
                client.BaseAddress = ivsBonusServiceUrl;
            });
        }

    /// <summary>
    /// Use in .Net framework or when no IOptions<IvsBonusServiceClientOptions> injected
    /// </summary>
    /// <param name="collection"></param>
    /// <param name="ivsBonusServiceUri"></param>
    public static void AddIvsBonusServiceClient(this IServiceCollection collection, Uri ivsBonusServiceUri)
    {
            collection.AddHttpClient<IBonusServiceClient, BonusServiceClient>((provider, client) =>
            {
                client.BaseAddress = ivsBonusServiceUri;
            });
        }

}