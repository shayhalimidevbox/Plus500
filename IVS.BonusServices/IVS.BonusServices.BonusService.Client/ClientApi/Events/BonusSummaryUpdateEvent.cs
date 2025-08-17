using IVS.BonusServices.BonusService.Client.ClientApi.Allocation;
using System.ComponentModel;

namespace IVS.BonusServices.BonusService.Client.ClientApi.Events;

[Description("RoutingKey=IVS.BonusServices.Events.Summary.Upsert")]
public class BonusSummaryUpdateEvent
{
    public long UserRoleId { get; set; }
    public BonusTypeSummaryApi BonusTypeSummary { get; set; }
}