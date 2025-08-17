using IVS.FuturesTradingServices.Enums;

namespace IVS.BonusServices.BonusService.Client.ClientApi.Allocation;

public class CreateBonusAllocationResultApi
{
    public bool IsSuccess { get; set; }
    public string ErrorMessage { get; set; }
    public EGeneralErrorType? ErrorType { get; set; }
}