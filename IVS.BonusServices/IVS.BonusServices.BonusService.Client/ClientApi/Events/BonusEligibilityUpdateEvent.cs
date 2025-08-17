using System.Collections.Generic;
using System.ComponentModel;
using IVS.BonusServices.BonusService.Client.Enums;

namespace IVS.BonusServices.BonusService.Client.ClientApi.Events;

[Description("RoutingKey=IVS.BonusServices.Events.Eligibility.Update")]
public class BonusEligibilityUpdateEvent
{
    public long UserRoleId { get; set; }
    public List<EBonusType> EligibleBonusTypes { get; set; }
}