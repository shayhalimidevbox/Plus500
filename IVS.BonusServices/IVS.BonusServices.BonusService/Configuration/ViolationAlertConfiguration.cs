using System.ComponentModel.DataAnnotations;

namespace IVS.BonusServices.BonusService.Configuration;

public class ViolationAlertConfiguration
{
    [Required]
    public string[] Emails { get; set; } = null!;
}