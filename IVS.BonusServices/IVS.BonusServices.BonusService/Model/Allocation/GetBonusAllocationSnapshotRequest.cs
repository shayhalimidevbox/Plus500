namespace IVS.BonusServices.BonusService.Model.Allocation;

public class GetBonusAllocationSnapshotRequest
{
    public DateTime SnapshotDate { get; set; }
    public int? MaximumRecords { get; set; }
    public int? StartIndex { get; set; }
}