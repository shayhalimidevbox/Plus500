namespace IVS.BonusServices.BonusService.Client.ClientApi.CfdBonuses;

public class GetBonusInfoResultApi
{
    public bool IsSuccess { get; set; }
    public string ErrorMessage { get; set; }
    public BonusInfoApi Output { get; set; }
}