namespace IVS.BonusServices.IvsMediator.Client.ClientApi.NotificationsApi
{
    public class SendUsageAlertRequest
    {
        public decimal TotalCommissions { get; set; }
        public decimal TotalUsedBonuses { get; set; }
        public decimal BonusesPercentage { get; set; }
    }
}