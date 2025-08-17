using System;

namespace IVS.BonusServices.IvsMediator.Models.Notifications
{
    public class SendPreExpiryNotificationRequest
    {
        public DateTime ExpiryDate { get; set; }
        public decimal RemainingAmountInUserCurrency { get; set; }
        public Guid NotificationId { get; set; }
        public string NotificationTypeName { get; set; }
        public UserRoleNotificationInfo UserRoleNotificationInfo { get; set; }
    }
}