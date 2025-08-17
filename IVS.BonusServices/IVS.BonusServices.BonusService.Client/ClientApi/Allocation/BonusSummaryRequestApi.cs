using System.ComponentModel.DataAnnotations;
using IVS.Enums;

namespace IVS.BonusServices.BonusService.Client.ClientApi.Allocation;

public class BonusSummaryRequestApi
{
    [Required]
    public long UserRoleId { get; set; }
    [Required]
    public EProductType ProductType { get; set; }
    [Required]
    public ERegulationType RegulationType { get; set; }
    [Required]
    public bool IsFirstDepositor { get; set; }
}