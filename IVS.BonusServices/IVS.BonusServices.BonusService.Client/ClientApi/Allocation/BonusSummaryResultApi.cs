using System;
using System.Collections.Generic;
using IVS.BonusServices.BonusService.Client.Enums;

namespace IVS.BonusServices.BonusService.Client.ClientApi.Allocation;

public class BonusSummaryResultApi
{
    public bool IsSuccess { get; set; }
    public string ErrorMessage { get; set; }
    public BonusSummaryResponseApi Output { get; set; }
}

public class BonusSummaryResponseApi
{
    public List<BonusTypeSummaryApi> BonusTypesSummary { get; set; }
    public List<EBonusType> EligibleBonusTypes { get; set; }
    public bool HasBonusHistory { get; set; }
}

public class BonusTypeSummaryApi
{
    public DateTime LastUpdateDate { get; set; }
    public EBonusType BonusType { get; set; }
    public decimal ActiveBonusAmount { get; set; }
}