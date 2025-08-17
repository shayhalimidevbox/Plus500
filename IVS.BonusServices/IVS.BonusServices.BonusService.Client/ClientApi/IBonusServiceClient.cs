using IVS.BonusServices.BonusService.Client.ClientApi.Allocation;
using IVS.BonusServices.BonusService.Client.ClientApi.Configuration;

namespace IVS.BonusServices.BonusService.Client.ClientApi;

public interface IBonusServiceClient
{
    IBonusConfigurationClient Configuration { get; }
    IBonusAllocationClient Allocation { get; }
}