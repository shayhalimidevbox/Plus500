using System;
using System.Threading;
using System.Threading.Tasks;
using IVS.BonusServices.IvsMediator.Client.ClientApi.NotificationsApi;

namespace IVS.BonusServices.IvsMediator.Client.ClientApi
{
    public interface INotificationsClient
    {
        Task<SendNotificationResponseApi> SendBonusExpiryNotificationAsync(SendExpiryNotificationRequestApi requestApi, CancellationToken token);

        Task<SendNotificationResponseApi> SendBonusAllocationNotificationAsync(
            SendAllocationNotificationRequestApi requestApi, CancellationToken token);

        Task<SendNotificationResponseApi> SendBonusPreExpiryNotificationAsync(SendPreExpiryNotificationRequestApi requestApi, CancellationToken token);

        Task<SendGeneralEmailFromAdminResultApi> SendGeneralEmailFromAdminAsync(SendGeneralEmailFromAdminRequestApi requestApi, CancellationToken token);
    }

    public class NotificationsClient : INotificationsClient
    {
        private readonly IIvsMediatorServiceClientRefit _refitClient;

        public NotificationsClient(IIvsMediatorServiceClientRefit refitClient)
        {
            _refitClient = refitClient;
        }

        public async Task<SendNotificationResponseApi> SendBonusExpiryNotificationAsync(SendExpiryNotificationRequestApi requestApi, CancellationToken token)
        {
            try
            {
                return await _refitClient.SendBonusExpiryNotificationAsync(requestApi, token).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                return new SendNotificationResponseApi()
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message
                };
            }
        }

        public async Task<SendNotificationResponseApi> SendBonusAllocationNotificationAsync(SendAllocationNotificationRequestApi requestApi, CancellationToken token)
        {
            try
            {
                return await _refitClient.SendBonusAllocationNotificationAsync(requestApi, token).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                return new SendNotificationResponseApi()
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message
                };
            }
        }

        public async Task<SendNotificationResponseApi> SendBonusPreExpiryNotificationAsync(SendPreExpiryNotificationRequestApi requestApi, CancellationToken token)
        {
            try
            {
                return await _refitClient.SendBonusPreExpiryNotificationAsync(requestApi, token).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                return new SendNotificationResponseApi()
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message
                };
            }
        }

        public async Task<SendGeneralEmailFromAdminResultApi> SendGeneralEmailFromAdminAsync(SendGeneralEmailFromAdminRequestApi requestApi, CancellationToken token)
        {
            try
            {
                await _refitClient.SendGeneralEmailFromAdminAsync(requestApi, token).ConfigureAwait(false);
                return new SendGeneralEmailFromAdminResultApi
                {
                    IsSuccess = true,
                };
            }
            catch (Exception e)
            {
                return new SendGeneralEmailFromAdminResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message
                };
            }
        }
    }
}
