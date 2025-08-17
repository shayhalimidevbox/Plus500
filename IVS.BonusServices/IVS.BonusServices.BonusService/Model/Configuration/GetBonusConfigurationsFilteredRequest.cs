using IVS.BonusServices.BonusService.Client.Enums;
using IVS.Enums;

namespace IVS.BonusServices.BonusService.Model.Configuration;

public class GetBonusConfigurationsFilteredRequest
{
    public string? Name { get; set; }
    public long? BonusConfigurationId { get; set; }
    public bool? IsEnabled { get; set; }
    public EProductType? ProductType { get; set; }
    public ERegulationType? RegulationType { get; set; }
    public EBonusEventType[]? EventType { get; set; }
    public EBonusType[]? BonusType { get; set; }
    public bool? HasBonusCode { get; set; }
    public string? BonusCode { get; set; }
}