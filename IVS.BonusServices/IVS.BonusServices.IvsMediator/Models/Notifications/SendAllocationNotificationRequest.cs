using System;

namespace IVS.BonusServices.IvsMediator.Models.Notifications
{
    public class SendAllocationNotificationRequest
    {
        public Guid NotificationId { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public decimal BonusAmountInUserCurrency { get; set; }
        public string NotificationTypeName { get; set; }
        public UserRoleNotificationInfo UserRoleNotificationInfo { get; set; }
    }
}