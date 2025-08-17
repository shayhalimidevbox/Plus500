using IVS.FuturesTradingServices.Enums;

namespace IVS.BonusServices.BonusService.Model.Allocation;

public class GetBonusAllocationsFilteredResult
{
    public bool IsSuccess { get; set; }
    public List<BonusAllocationBundle>? Records { get; set; }
    public int? TotalRecords { get; set; }
    public BonusAllocationCalcTotal? CalcTotalAmounts { get; set; }
    public EGeneralErrorType? ErrorType { get; set; }
    public string? ErrorMessage { get; set; }
}

public class BonusAllocationCalcTotal
{
    public decimal TotalBonusAmountInUserCurrency { get; set; }
    public decimal TotalRemainingAmountInUserCurrency { get; set; }
    public decimal TotalAccumulatedAmountInUserCurrency { get; set; }
}