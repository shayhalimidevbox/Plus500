namespace IVS.BonusServices.IvsMediator.Client.ClientApi.NotificationsApi
{
    public class SendViolationAlertRequestApi
    {
        public long UserRoleId { get; set; }
        public decimal BonusAmount  { get; set; }
        public decimal TotalCommissions { get; set; }
    }
}