using System;
using System.ComponentModel.DataAnnotations;
using IVS.Enums;

namespace IVS.BonusServices.IvsMediator.Client.ClientApi.NotificationsApi
{
    public class SendAllocationNotificationRequestApi
    {
        [Required]
        public Guid NotificationId { get; set; }
        public DateTime? ExpiryDate { get; set; }
        [Required]
        public decimal BonusAmountInUserCurrency { get; set; }
        [Required]
        public string NotificationTypeName { get; set; }
        [Required]
        public UserRoleNotificationInfoApi UserRoleNotificationInfo { get; set; }
    }
}
