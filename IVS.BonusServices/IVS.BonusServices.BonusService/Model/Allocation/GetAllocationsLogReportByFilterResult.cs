using IVS.BonusServices.BonusService.Client.Enums;
using IVS.FuturesTradingServices.Enums;

namespace IVS.BonusServices.BonusService.Model.Allocation;

public class GetAllocationsLogReportByFilterResult
{
    public bool IsSuccess { get; set; }
    public List<AllocationsLogRecord>? Records { get; set; }
    public int? TotalRecords { get; set; }
    public string? ErrorMessage { get; set; }
}

public class AllocationsLogRecord
{
    public long BonusAllocationLogId { get; set; }
    public decimal AmountInUserCurrency { get; set; }
    public decimal RemainingAmountInUserCurrency { get; set; }
    public long? TriggerId { get; set; }
    public ECommissionType? CommissionType { get; set; }
    public long? TradeId { get; set; }
    public DateTime CreationDate { get; set; }
    public EBonusAllocationStatus Status { get; set; }
}