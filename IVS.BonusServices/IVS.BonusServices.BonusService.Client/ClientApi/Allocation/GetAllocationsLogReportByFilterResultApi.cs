using System;
using System.Collections.Generic;
using IVS.BonusServices.BonusService.Client.Enums;
using ECommissionType = IVS.FuturesTradingServices.Enums.ECommissionType;

namespace IVS.BonusServices.BonusService.Client.ClientApi.Allocation;

public class GetAllocationsLogReportByFilterResultApi
{
    public bool IsSuccess { get; set; }
    public List<AllocationsLogRecordApi> Records { get; set; }
    public int TotalRecords { get; set; }
    public string ErrorMessage { get; set; }
}

public class AllocationsLogRecordApi
{
    public long BonusAllocationLogId { get; set; }
    public decimal AmountInUserCurrency { get; set; }
    public decimal RemainingAmountInUserCurrency { get; set; }
    public long? TriggerId { get; set; }
    public ECommissionType? CommissionType { get; set; }
    public long? TradeId { get; set; }
    public DateTime CreationDate { get; set; }
    public EBonusAllocationStatus Status { get; set; }
}