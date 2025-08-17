using System.Threading;
using System.Threading.Tasks;
using IVS.BonusServices.IvsMediator.Models.Notifications;
using IVS.NotificationService.Client.SDK.Entities;

namespace IVS.BonusServices.IvsMediator.Services
{
    public interface INotificationProcessor
    {
        Task SendBonusExpiryNotificationAsync(SendExpiryNotificationRequest request, CancellationToken token);
        Task SendBonusAllocationNotificationAsync(SendAllocationNotificationRequest request, CancellationToken token);
        Task SendBonusPreExpiryNotificationAsync(SendPreExpiryNotificationRequest request, CancellationToken token);
        Task SendGeneralEmailFromAdminAsync(SendGeneralEmailFromAdminRequest request, CancellationToken token);
    }

    public class NotificationProcessor : INotificationProcessor
    {
        private readonly IBonusNotificationApiBuilder _bonusNotificationApiBuilder;
        private readonly IIvsNotificationServiceClient _notificationServiceClient;

        public NotificationProcessor(IBonusNotificationApiBuilder bonusNotificationApiBuilder, IIvsNotificationServiceClient notificationServiceClient)
        {
            _bonusNotificationApiBuilder = bonusNotificationApiBuilder;
            _notificationServiceClient = notificationServiceClient;
        }

        public async Task SendBonusExpiryNotificationAsync(SendExpiryNotificationRequest request, CancellationToken token)
        {
            var ivsNotification = _bonusNotificationApiBuilder.BuildBonusExpiryNotification(request);
            await _notificationServiceClient.CreateAsync(ivsNotification);
        }

        public async Task SendBonusAllocationNotificationAsync(SendAllocationNotificationRequest request, CancellationToken token)
        {
            var ivsNotification = _bonusNotificationApiBuilder.BuildBonusAllocationNotification(request);
            await _notificationServiceClient.CreateAsync(ivsNotification);
        }

        public async Task SendBonusPreExpiryNotificationAsync(SendPreExpiryNotificationRequest request, CancellationToken token)
        {
            var ivsNotification = _bonusNotificationApiBuilder.BuildBonusPreExpiryNotification(request);
            await _notificationServiceClient.CreateAsync(ivsNotification);
        }

        public async Task SendGeneralEmailFromAdminAsync(SendGeneralEmailFromAdminRequest request, CancellationToken token)
        {
            await _notificationServiceClient.SendGeneralEmailFromAdminAsync(request, token);
        }
    }
}