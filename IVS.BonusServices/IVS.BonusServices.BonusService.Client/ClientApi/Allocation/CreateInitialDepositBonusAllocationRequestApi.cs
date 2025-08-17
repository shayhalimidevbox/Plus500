using System.ComponentModel.DataAnnotations;
using IVS.Enums;

namespace IVS.BonusServices.BonusService.Client.ClientApi.Allocation;

public class CreateInitialDepositBonusAllocationRequestApi
{
    [Required]
    public long UserRoleId { get; set; }
    public EProductType ProductType { get; set; }
    public ERegulationType RegulationType { get; set; }
    [Required]
    public decimal DepositAmountInUserCurrency { get; set; }
    [Required]
    public bool PreFirstDeposit { get; set; }
    public string BonusCode { get; set; }
    public long? BonusConfigurationId { get; set; }
}