using IVS.BonusServices.BonusService.Client.Enums;

namespace IVS.BonusServices.BonusService.Model.Allocation;

public class BonusSummaryResponse
{
    public IEnumerable<BonusTypeSummary> BonusTypesSummary { get; set; } = null!;
    public List<EBonusType> EligibleBonusTypes { get; set; } = null!;
    public bool HasBonusHistory { get; set; }
}

public class BonusTypeSummary
{
    public DateTime LastUpdateDate { get; set; }
    public EBonusType BonusType { get; set; }
    public decimal ActiveBonusAmount { get; set; }
}