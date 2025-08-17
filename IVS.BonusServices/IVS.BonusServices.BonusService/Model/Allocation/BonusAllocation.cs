using IVS.BonusServices.BonusService.Client.Enums;

namespace IVS.BonusServices.BonusService.Model.Allocation;

public class BonusAllocation
{
    public long BonusAllocationId { get; set; }
    public DateTime CreationDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public long BonusConfigurationId { get; set; }
    public uint Revision { get; set; }
    public long UserRoleId { get; set; }
    public DateTime LastUpdateDate { get; set; }
    public EBonusAllocationStatus Status { get; set; }
    public decimal BonusAmountInUserCurrency { get; set; }
    public decimal RemainingAmountInUserCurrency { get; set; }
    public string? Comment { get; set; }
    public int? AssignedByAdminId { get; set; } 
}