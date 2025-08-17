namespace IVS.BonusServices.BonusService.Model.Allocation;

public class BonusAllocationUpdateResult
{
    public bool IsSuccess { get; set; }
    public EBonusAllocationUpdateErrorType? ErrorType { get; set; }
    public string? ErrorMessage { get; set; }
}

public enum EBonusAllocationUpdateErrorType
{
    ConcurrencyError
}