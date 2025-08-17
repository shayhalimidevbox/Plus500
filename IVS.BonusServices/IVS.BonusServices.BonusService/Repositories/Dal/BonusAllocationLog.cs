using IVS.BonusServices.BonusService.Client.Enums;
using System.ComponentModel.DataAnnotations;

namespace IVS.BonusServices.BonusService.Repositories.Dal;

public class BonusAllocationLog
{
    [Key]
    public long BonusAllocationLogId { get; set; }
    public long BonusAllocationId { get; set; }
    public BonusAllocation BonusAllocation { get; set; } = null!;
    public DateTime CreationDate { get; set; }
    public EBonusAllocationStatus Status { get; set; }
    public decimal AmountInUserCurrency { get; set; }
    public decimal RemainingAmountInUserCurrency { get; set; }
    public long? TriggerId { get; set; }
}