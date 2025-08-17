using IVS.BonusServices.BonusService.Client.Enums;

namespace IVS.BonusServices.BonusService.Model.Configuration;

public class UpdateBonusConfigurationResult
{
    public bool IsSuccess { get; set; }
    public BonusConfiguration? Output { get; set; }
    public EUpdateBonusConfigurationErrorType? ErrorType { get; set; }
    public string? ErrorMessage { get; set; }
}