namespace IVS.BonusServices.BonusService.Model.Allocation;

public class BonusAllocationUpdateRequest
{
    public BonusAllocation ModifiedAllocation { get; set; } = null!;
    public long? TriggerId { get; set; }

}