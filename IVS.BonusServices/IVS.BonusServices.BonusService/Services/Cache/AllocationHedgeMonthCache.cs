using System.Collections.Concurrent;
using IVS.BonusServices.BonusService.Client.Enums;

namespace IVS.BonusServices.BonusService.Services.Cache;

public class AllocationHedgeMonthCache
{
    public AllocationHedgeMonthCache()
    {
        BonusAllocationsPerBonusType = new Dictionary<EBonusType, ConcurrentDictionary<long, BonusConfigurationAllocations>>();
        Enum.GetValues<EBonusType>().ToList().ForEach(t =>
            BonusAllocationsPerBonusType[t] = new ConcurrentDictionary<long, BonusConfigurationAllocations>());
    }

    public Dictionary<EBonusType, ConcurrentDictionary<long, BonusConfigurationAllocations>> BonusAllocationsPerBonusType { get; }
}


public class BonusConfigurationAllocations
{
    public decimal AllocatedAmountInUsd { get; set; }
    public decimal? MaxAllocationAmountInUsd { get; set; } = 0;
}