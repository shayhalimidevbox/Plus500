using IVS.BonusServices.BonusService.Client.Enums;

namespace IVS.BonusServices.BonusService.Model.Configuration;

public class CreateBonusConfigurationResult
{
    public bool IsSuccess { get; set; }
    public BonusConfiguration? Output { get; set; }
    public ECreateBonusConfigurationErrorType? ErrorType { get; set; }
    public string? ErrorMessage { get; set; }
}