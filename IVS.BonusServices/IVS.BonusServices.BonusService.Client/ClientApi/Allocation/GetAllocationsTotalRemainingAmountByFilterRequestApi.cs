using System.ComponentModel.DataAnnotations;

namespace IVS.BonusServices.BonusService.Client.ClientApi.Allocation;

public class GetAllocationsTotalRemainingAmountByFilterRequestApi
{
    [Required]
    public long UserRoleId { get; set; }
}