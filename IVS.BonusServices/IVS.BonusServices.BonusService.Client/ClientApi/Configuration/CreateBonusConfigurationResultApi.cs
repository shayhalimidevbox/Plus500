using IVS.BonusServices.BonusService.Client.Enums;

namespace IVS.BonusServices.BonusService.Client.ClientApi.Configuration;

public class CreateBonusConfigurationResultApi
{
    public bool IsSuccess { get; set; }
    public BonusConfigurationApi Output { get; set; }
    public ECreateBonusConfigurationErrorType? ErrorType { get; set; }
    public string ErrorMessage { get; set; }
}