using System;
using System.ComponentModel.DataAnnotations;
using IVS.BonusServices.BonusService.Client.Enums;

namespace IVS.BonusServices.BonusService.Client.ClientApi.Allocation;

public class GetAllocationsTotalAllocatedAmountByFilterRequestApi
{
    [Required]
    public DateTime From { get; set; }
    [Required]
    public DateTime To { get; set; }
    [Required]
    public long UserRoleId { get; set; }
    public EBonusType? BonusType{ get; set; }
}