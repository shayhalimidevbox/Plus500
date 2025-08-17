using IVS.BonusServices.BonusService.Client.Enums;

namespace IVS.BonusServices.BonusService.Model.Allocation;

public class BonusAllocationLog
{
    public long BonusAllocationLogId { get; set; }
    public long BonusAllocationId { get; set; }
    public DateTime CreationDate { get; set; }
    public EBonusAllocationStatus Status { get; set; }
    public decimal AmountInUserCurrency { get; set; }
    public decimal RemainingAmountInUserCurrency { get; set; }
    public long? TriggerId { get; set; }
}