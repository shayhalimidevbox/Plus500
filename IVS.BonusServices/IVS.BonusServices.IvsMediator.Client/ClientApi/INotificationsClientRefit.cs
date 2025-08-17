using System.Threading;
using System.Threading.Tasks;
using IVS.BonusServices.IvsMediator.Client.ClientApi.NotificationsApi;
using Refit;

namespace IVS.BonusServices.IvsMediator.Client.ClientApi
{
    public interface INotificationsClientRefit
    {
        [Post("/Notifications/SendBonusPreExpiryNotification")]
        Task<SendNotificationResponseApi> SendBonusPreExpiryNotificationAsync(SendPreExpiryNotificationRequestApi requestApi, CancellationToken token);
        [Post("/Notifications/SendBonusExpiryNotification")]
        Task<SendNotificationResponseApi> SendBonusExpiryNotificationAsync(SendExpiryNotificationRequestApi requestApi, CancellationToken token);
        [Post("/Notifications/SendBonusAllocationNotification")]
        Task<SendNotificationResponseApi> SendBonusAllocationNotificationAsync(SendAllocationNotificationRequestApi requestApi, CancellationToken token);
        [Post("/Notifications/SendGeneralEmailFromAdmin")]
        Task<SendGeneralEmailFromAdminResultApi> SendGeneralEmailFromAdminAsync(SendGeneralEmailFromAdminRequestApi request, CancellationToken token);
    }
}