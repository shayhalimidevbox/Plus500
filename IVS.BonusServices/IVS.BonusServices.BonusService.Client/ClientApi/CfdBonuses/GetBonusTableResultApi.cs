using System.Collections.Generic;

namespace IVS.BonusServices.BonusService.Client.ClientApi.CfdBonuses;

public class GetBonusTableResultApi
{
    public bool IsSuccess { get; set; }
    public string ErrorMessage { get; set; }
    public List<BonusTableRecordApi> Output { get; set; }
}