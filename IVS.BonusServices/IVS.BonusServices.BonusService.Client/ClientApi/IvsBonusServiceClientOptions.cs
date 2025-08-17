using System.ComponentModel.DataAnnotations;

namespace IVS.BonusServices.BonusService.Client.ClientApi;

public class IvsBonusServiceClientOptions
{
    public const string SectionName = "IvsBonusServiceClient";
    [Required]
    public string IvsBonusServiceUrl { get; set; }
}