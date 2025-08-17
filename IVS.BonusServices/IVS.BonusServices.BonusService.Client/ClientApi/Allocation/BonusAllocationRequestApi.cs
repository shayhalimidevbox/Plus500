using System;
using IVS.BonusServices.BonusService.Client.Enums;
using IVS.FuturesTradingServices.Enums;
using EBonusType = IVS.BonusServices.BonusService.Client.Enums.EBonusType;
using EBonusEventType = IVS.BonusServices.BonusService.Client.Enums.EBonusEventType;

namespace IVS.BonusServices.BonusService.Client.ClientApi.Allocation;

public class BonusAllocationRequestApi
{
    public int? StartIndex { get; set; }
    public int? MaximumRecords { get; set; }
    public EGetAllocationsOrderBy? OrderBy { get; set; }
    public bool? IsDescending { get; set; }
    
    public bool CalcTotal { get; set; }
    
    public DateTime? MinCreationDate { get; set; }
    public DateTime? MaxCreationDate { get; set; }
    public DateTime? MinModifiedDate { get; set; }
    public DateTime? MaxModifiedDate { get; set; }
    public DateTime? MinExpiryDate { get; set; }
    public DateTime? MaxExpiryDate { get; set; }
    public EBonusType[] BonusTypes { get; set; }
    public EBonusEventType[] BonusEventTypes { get; set; }
    public EBonusAllocationStatus[] Status { get; set; }
    public long? UserRoleId { get; set; }
    public long[] UserRoleIds { get; set; }
    
    public long[] AllocationIds { get; set; }
    public long? BonusConfigurationId { get; set; }
    public string BonusCode { get; set; }
    public bool? HasBonusCode { get; set; }
}

public class BonusAllocationSnapshotRequestApi 
{
    public DateTime? SnapshotDate { get; set; }
    public int? StartIndex { get; set; }
    public int? MaximumRecords { get; set; }
}
