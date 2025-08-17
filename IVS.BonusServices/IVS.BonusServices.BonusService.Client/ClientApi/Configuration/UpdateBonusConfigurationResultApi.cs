using IVS.BonusServices.BonusService.Client.Enums;

namespace IVS.BonusServices.BonusService.Client.ClientApi.Configuration;

public class UpdateBonusConfigurationResultApi
{
    public bool IsSuccess { get; set; }
    public BonusConfigurationApi Output { get; set; }
    public EUpdateBonusConfigurationErrorType? ErrorType { get; set; }
    public string ErrorMessage { get; set; }
}