using System;
using System.ComponentModel.DataAnnotations;

namespace IVS.BonusServices.IvsMediator.Client.ClientApi.NotificationsApi
{
    public class SendExpiryNotificationRequestApi
    {
        [Required]
        public DateTime CreationDate { get; set; }
        [Required]
        public decimal RemainingAmountInUserCurrency { get; set; }
        [Required]
        public DateTime ExpiryDate { get; set; }
        [Required]
        public Guid NotificationId { get; set; }
        [Required]
        public string NotificationTypeName { get; set; }
        [Required]
        public UserRoleNotificationInfoApi UserRoleNotificationInfo { get; set; }
    }
}