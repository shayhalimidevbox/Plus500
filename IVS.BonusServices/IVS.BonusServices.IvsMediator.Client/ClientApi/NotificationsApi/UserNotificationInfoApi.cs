using IVS.Enums;
using System.ComponentModel.DataAnnotations;

namespace IVS.BonusServices.IvsMediator.Client.ClientApi.NotificationsApi
{
    public class UserRoleNotificationInfoApi
    {
        [Required]
        public long UserRoleId { get; set; }
        [Required]
        public EProductType ProductType { get; set; }
        [Required]
        public int UserId { get; set; }
        [Required]
        public string UserTimeZone { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string CultureInfoName { get; set; }
        [Required]
        public string CurrencyId { get; set; }
        [Required]
        public string AddressCountryCode { get; set; }
        [Required]
        public string LanguageCode { get; set; }
    }
}
