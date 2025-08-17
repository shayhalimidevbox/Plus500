using System.Collections.Generic;
using IVS.BonusServices.BonusService.Client.Enums;

namespace IVS.BonusServices.BonusService.Client.ClientApi.CfdBonuses;

public class GrantCfdBonusToCustomerApi
{
    public List<BonusGrantCustomers> CustomersWhoGrantedBonus { get; set; }
}

public class BonusGrantCustomers
{
    public int CustomerId { get; set; }
    public EBonusEventType BonusEventType { get; set; }
    public int BonusId { get; set; }
}