using System.Collections.Generic;
using IVS.BonusServices.BonusService.Client.Enums;

namespace IVS.BonusServices.BonusService.Client.ClientApi.CfdBonuses;

public class BonusGrantRequestApi
{
    public int? BonusId { get; set; }
    public EBonusEventType BonusEventType { get; set; }
    public List<int> CustomersIds { get; set; }
}