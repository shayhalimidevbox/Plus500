using IVS.BonusServices.BonusService.Client.Enums;
using System;
using System.Collections.Generic;

namespace IVS.BonusServices.BonusService.Client.ClientApi.Allocation;

public class GetBonusAllocationsLogResultApi
{
    public bool IsSuccess { get; set; }
    public string ErrorMessage { get; set; }
    public List<BonusAllocationLogApi> Output { get; set; }
}

public class BonusAllocationLogApi
{
    public long BonusAllocationLogId { get; set; }
    public long BonusAllocationId { get; set; }
    public DateTime CreationDate { get; set; }
    public EBonusAllocationStatus Status { get; set; }
    public decimal AmountInUserCurrency { get; set; }
    public long? TriggerId { get; set; }
    public EBonusType BonusType { get; set; }
    public EBonusEventType BonusEventType { get; set; }
}