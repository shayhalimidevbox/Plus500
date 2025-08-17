using IVS.BonusServices.BonusService.Client.Enums;
using System;
using System.Collections.Generic;
using IVS.FuturesTradingServices.Enums;
using EBonusType = IVS.BonusServices.BonusService.Client.Enums.EBonusType;
using EBonusEventType = IVS.BonusServices.BonusService.Client.Enums.EBonusEventType;

namespace IVS.BonusServices.BonusService.Client.ClientApi.Allocation;

public class BonusAllocationResultApi
{
    public bool IsSuccess { get; set; }
    public int? TotalRecords { get; set; }
    public List<BonusAllocationApi> Records { get; set; }
    public BonusAllocationCalcTotalApi CalcTotalAmounts { get; set; }
    public EGeneralErrorType? ErrorType { get; set; }
    public string ErrorMessage { get; set; }
}

public class BonusAllocationApi
{
    public long UserRoleId { get; set; }
    public long BonusAllocationId { get; set; }
    public long BonusConfigurationId { get; set; }
    public uint? MaxBonusCountPerUser { get; set; }
    public DateTime CreationDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public DateTime LastUpdateDate { get; set; }
    public EBonusAllocationStatus Status { get; set; }
    public decimal BonusAmountInUserCurrency { get; set; }
    public decimal Remaining { get; set; }
    public decimal Accumulated { get; set; }
    public EBonusType BonusType { get; set; }
    public EBonusEventType BonusEventType { get; set; }
    public string BonusCode { get; set; }
    public int? AssignedByAdminId { get; set; }
}

public class BonusAllocationCalcTotalApi
{
    public decimal TotalBonusAmountInUserCurrency { get; set; }
    public decimal TotalRemainingAmountInUserCurrency { get; set; }
    public decimal TotalAccumulatedAmountInUserCurrency { get; set; }
}