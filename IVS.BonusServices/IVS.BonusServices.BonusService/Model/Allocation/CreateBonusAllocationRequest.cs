using IVS.BonusServices.BonusService.Client.Enums;
using IVS.Enums;

namespace IVS.BonusServices.BonusService.Model.Allocation;

public class CreateBonusAllocationRequest
{
    public long UserRoleId { get; set; }
    public EProductType ProductType { get; set; }
    public ERegulationType RegulationType { get; set; }
    public string? BonusCode { get; set; }
}


public class CreateDepositBasedAllocationRequest : CreateBonusAllocationRequest
{
    public decimal DepositAmountInUserCurrency { get; set; }
    public bool PreFirstDeposit { get; set; }
    public long? BonusConfigurationId { get; set; }
}

public class CreateOngoingBonusAllocationRequest : CreateBonusAllocationRequest
{
    public long BonusConfigurationId { get; set; }
    public EAdminPermissionLevel AdminPermissionLevel { get; set; }
    public string Comment { get; set; } = null!;
    public int? AssignedByAdminId { get; set; }
}

public class CreateCashBonusAllocationRequest : CreateBonusAllocationRequest
{
    public long BonusConfigurationId { get; set; }
    public string Comment { get; set; } = null!;
    public int? AssignedByAdminId { get; set; }
    public EAdminPermissionLevel AdminPermissionLevel { get; set; }
}

