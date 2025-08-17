namespace IVS.BonusServices.BonusService.Model.Allocation;

public class GetBonusAllocationsAmountsSnapshotRequest
{
    public long[] BonusAllocationsIds { get; set; }
    public DateTime SnapshotDate { get; set; }
}