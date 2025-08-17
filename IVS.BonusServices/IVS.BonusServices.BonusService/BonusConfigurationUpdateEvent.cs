using System.ComponentModel;

namespace IVS.BonusServices.BonusService;

[Description("RoutingKey=IVS.BonusService.Events.Configuration.Update")]
public class BonusConfigurationUpdateEvent
{
    public long BonusConfigurationId { get; set; }
    public decimal? MaxAllocationAmountInUsd { get; set; }
}