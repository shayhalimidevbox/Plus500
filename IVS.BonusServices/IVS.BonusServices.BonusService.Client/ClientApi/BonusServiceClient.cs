using System;
using System.Net.Http;
using IVS.BonusServices.BonusService.Client.ClientApi.Allocation;
using IVS.BonusServices.BonusService.Client.ClientApi.Configuration;
using Refit;

namespace IVS.BonusServices.BonusService.Client.ClientApi;

public class BonusServiceClient : IBonusServiceClient
{
    public BonusServiceClient(HttpClient httpClient)
    {
            var bonusServiceClientRefit = RestService.For<IBonusServiceClientRefit>(httpClient);
            Configuration = new BonusConfigurationClient(bonusServiceClientRefit);
            Allocation = new BonusAllocationClient(bonusServiceClientRefit);
            Health = new BonusHealthClient(bonusServiceClientRefit);
        }

    public IBonusConfigurationClient Configuration { get; }
    public IBonusAllocationClient Allocation { get; }
    public IBonusHealthClient Health { get; set; }
}