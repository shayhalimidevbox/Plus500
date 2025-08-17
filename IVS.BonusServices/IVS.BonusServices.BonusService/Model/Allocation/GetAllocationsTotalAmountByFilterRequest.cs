using IVS.BonusServices.BonusService.Client.Enums;

namespace IVS.BonusServices.BonusService.Model.Allocation;

public class GetAllocationsTotalAmountByFilterRequest
{
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public long UserRoleId { get; set; }
    public EBonusType? BonusType{ get; set; }
    public EBonusAllocationStatus[]? BonusAllocationStatuses { get; set; }
    public bool? GetRemainingAmount { get; set; }
}