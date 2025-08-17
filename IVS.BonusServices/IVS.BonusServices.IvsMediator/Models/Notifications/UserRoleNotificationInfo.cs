using System.Globalization;
using IVS.Common.Interfaces;

namespace IVS.BonusServices.IvsMediator.Models.Notifications
{
    public class UserRoleNotificationInfo
    {
        public long UserRoleId { get; set; }
        public EProductType ProductType { get; set; }
        public int UserId { get; set; }
        public string UserTimeZone { get; set; }
        public string FirstName { get; set; }
        public CultureInfo CultureInfo { get; set; }
        public string CurrencyId { get; set; }
        public string AddressCountryCode { get; set; }
        public string LanguageCode { get; set; }
    }
}