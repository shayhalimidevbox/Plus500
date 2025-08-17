using System.Linq;

namespace IVS.BonusServices.BonusService.Client.Enums;

public enum EBonusAllocationStatus
{
    Allocated,
    Fulfilled,
    PartiallyUsed,
    Expired,
}

public static class EBonusAllocationStatusExtensions
{
    public static bool IsActive(this EBonusAllocationStatus @this) => Active.Contains(@this);

    public static readonly EBonusAllocationStatus[] Active = new EBonusAllocationStatus[]
        {
            EBonusAllocationStatus.Allocated,
            EBonusAllocationStatus.PartiallyUsed
        };
}