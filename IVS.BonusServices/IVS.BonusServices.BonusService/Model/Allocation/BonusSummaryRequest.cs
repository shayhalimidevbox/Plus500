using IVS.Enums;

namespace IVS.BonusServices.BonusService.Model.Allocation;

public class BonusSummaryRequest
{
    public long UserRoleId { get; set; }
    public EProductType ProductType { get; set; }
    public ERegulationType RegulationType { get; set; }
    public bool IsFirstDepositor { get; set; }
}