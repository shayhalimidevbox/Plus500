using IVS.Enums;

namespace IVS.BonusServices.BonusService.Client.ClientApi.CfdBonuses;

public class GetBonusTableRequestApi
{
    public string CountryCode { get; set; }
    public EOperatorType OperatorType { get; set; }
}