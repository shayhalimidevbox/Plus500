using System;
using System.ComponentModel;
using IVS.BonusServices.BonusService.Client.Enums;
using IVS.Enums;

namespace IVS.BonusServices.BonusService.Client.ClientApi.Events;

[Description("RoutingKey=IVS.BonusService.Events.Allocation.Update.*")]
public class BonusAllocationUpdateEvent
{
    public long UserRoleId { get; set; }
    public EBonusType BonusType { get; set; }
    public long AllocationId { get; set; }
    public decimal BonusAmount { get; set; }
    public decimal RemainingAmount { get; set; }
    public long BonusConfigurationId { get; set; }
    public bool IsAllocated { get; set; }
    public DateTime AllocationCreationDate { get; set; }
}
public static class BonusAllocationUpdateEventExtensions
{
    public static string GetRoutingKeyForProduct(EProductType productType) => $"{BonusServiceEventsClient.ExchangeName}.Allocation.Update.{productType}";
}