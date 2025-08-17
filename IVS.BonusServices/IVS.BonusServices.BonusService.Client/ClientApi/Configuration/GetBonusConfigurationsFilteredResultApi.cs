using System.Collections.Generic;

namespace IVS.BonusServices.BonusService.Client.ClientApi.Configuration;

public class GetBonusConfigurationsFilteredResultApi
{
    public bool IsSuccess { get; set; }
    public string ErrorMessage { get; set; }
    public List<BonusConfigurationApi> Output { get; set; }
}