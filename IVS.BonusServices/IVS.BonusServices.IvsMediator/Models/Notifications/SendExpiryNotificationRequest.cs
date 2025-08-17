using System;

namespace IVS.BonusServices.IvsMediator.Models.Notifications
{
    public class SendExpiryNotificationRequest
    {
        public DateTime CreationDate { get; set; }
        public decimal RemainingAmountInUserCurrency { get; set; }
        public DateTime ExpiryDate { get; set; }
        public Guid NotificationId { get; set; }
        public string NotificationTypeName { get; set; }
        public UserRoleNotificationInfo UserRoleNotificationInfo { get; set; }
    }
}