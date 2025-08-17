using System;
using System.ComponentModel.DataAnnotations;

namespace IVS.BonusServices.BonusService.Client.ClientApi.Allocation;

public class GetBonusAllocationsLogRequestApi
{
    [Required]
    public long UserRoleId { get; set; }
    [Required]
    public DateTime From { get; set; }
    [Required]
    public DateTime To { get; set; }
}