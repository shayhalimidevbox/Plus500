namespace IVS.BonusServices.BonusService.Client.ClientApi.CfdBonuses;

public class GrantCfdBonusToCustomerResultApi
{
    public bool IsSuccess { get; set; }
    public string ErrorMessage { get; set; }
    public GrantCfdBonusToCustomerApi Output { get; set; }
}