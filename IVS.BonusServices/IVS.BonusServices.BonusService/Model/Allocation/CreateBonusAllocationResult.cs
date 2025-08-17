using IVS.BonusServices.BonusService.Model.Configuration;
using IVS.FuturesTradingServices.Enums;

namespace IVS.BonusServices.BonusService.Model.Allocation;

public class CreateBonusAllocationResult
{
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
    public EGeneralErrorType? ErrorType { get; set; }
    public BonusConfiguration? SelectedBonusConfiguration { get; set; }
    
    public List<Client.Enums.EBonusType>? EligibleBonusType { get; set; }
}