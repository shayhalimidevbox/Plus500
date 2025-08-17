namespace IVS.BonusServices.IvsMediator.Client.ClientApi.NotificationsApi
{
    public class SendGeneralEmailFromAdminRequestApi
    {
        public string[] EmailAddresses { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
    }
}