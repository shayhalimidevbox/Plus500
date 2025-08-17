using IVS.Enums;

namespace IVS.BonusServices.BonusService.Client.ClientApi.Events;

public class BonusCommissionRefundEvent
{
    public long UserRoleId { get; set; }
    public decimal AmountInUserCurrency { get; set; }
    public long TradeId  { get; set; }
    public long BonusAllocationId { get; set; }
}
public static class BonusCommissionRefundEventExtensions
{
    public static string GetRoutingKeyForProduct(EProductType productType) =>
        $"{BonusServiceEventsClient.ExchangeName}.BonusCommissionRefund.{productType}";
}