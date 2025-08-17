namespace IVS.BonusServices.IvsMediator.Models.Notifications
{
    public class SendGeneralEmailFromAdminRequest
    {
        public string[] EmailAddresses { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
    }
}