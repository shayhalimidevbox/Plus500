using System.ComponentModel.DataAnnotations;
using IVS.BonusServices.BonusService.Client.Enums;
using IVS.Enums;

namespace IVS.BonusServices.BonusService.Client.ClientApi.Allocation;

public class CreateOngoingBonusAllocationRequestApi
{
    [Required]
    public long UserRoleId { get; set; }
    public EProductType ProductType { get; set; }
    public ERegulationType RegulationType { get; set; }
    [Required]
    public long BonusConfigurationId { get; set; }
    [Required]
    public EAdminPermissionLevel AdminPermissionLevel { get; set; }
    [Required]
    public string Comment { get; set; }
    public int? AssignedByAdminId { get; set; }
}