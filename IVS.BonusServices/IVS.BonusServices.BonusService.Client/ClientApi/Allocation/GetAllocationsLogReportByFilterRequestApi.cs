using IVS.BonusServices.BonusService.Client.Enums;

namespace IVS.BonusServices.BonusService.Client.ClientApi.Allocation;

public class GetAllocationsLogReportByFilterRequestApi
{
    public EGetBonusAllocationsLogReportByFiltersOrderBy OrderBy { get; set; }
    public bool IsDescending { get; set; } = true;
    public int StartIndex { get; set; }
    public int MaximumRecords { get; set; }
    public long? BonusAllocationId { get; set; }
}