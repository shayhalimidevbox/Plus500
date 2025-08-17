using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Model.Allocation;

namespace IVS.BonusServices.BonusService.Extensions;

public static class BonusAllocationExtensions
{
    public static decimal ToActiveBonusAmount(this IEnumerable<BonusAllocation> allocations)
    {
        return allocations.Sum(allocation => allocation.RemainingAmountInUserCurrency);
    }
}