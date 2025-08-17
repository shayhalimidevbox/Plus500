namespace IVS.BonusServices.BonusService.Client.ClientApi.CfdBonuses;

public class GetCfdEligibleForBonusResultApi
{
    public bool IsSuccess { get; set; }
    public bool IsEligibleForBonus { get; set; }
    public string ErrorMessage { get; set; }
}