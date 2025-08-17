using System;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using IVS.BonusServices.IvsMediator.Client.ClientApi;
using IVS.BonusServices.IvsMediator.Client.ClientApi.NotificationsApi;
using IVS.BonusServices.IvsMediator.Common;
using IVS.BonusServices.IvsMediator.Models.Notifications;
using IVS.BonusServices.IvsMediator.Services;

namespace IVS.BonusServices.IvsMediator.Controllers
{
    [RoutePrefix("Notifications")]
    public class NotificationsController : ApiController, INotificationsClientRefit
    {
        private readonly INotificationProcessor _notificationsProcessor;
        private readonly ApiMapper _mapper;

        public NotificationsController(INotificationProcessor notificationsProcessor, ApiMapper mapper)
        {
            _notificationsProcessor = notificationsProcessor;
            _mapper = mapper;
        }
        
        [HttpPost]
        [Route("SendGeneralEmailFromAdmin")]
        public async Task<SendGeneralEmailFromAdminResultApi> SendGeneralEmailFromAdminAsync(SendGeneralEmailFromAdminRequestApi requestApi, CancellationToken token)
        {
            var request = _mapper.Map<SendGeneralEmailFromAdminRequest>(requestApi);
            try
            {
                await _notificationsProcessor.SendGeneralEmailFromAdminAsync(request, token);
                return new SendGeneralEmailFromAdminResultApi()
                {
                    IsSuccess = true,
                };
            }
            catch (Exception e)
            {
                return new SendGeneralEmailFromAdminResultApi()
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message
                };
            }
        }

        [HttpPost]
        [Route("SendBonusExpiryNotification")]
        public async Task<SendNotificationResponseApi> SendBonusExpiryNotificationAsync(SendExpiryNotificationRequestApi requestApi, CancellationToken token)
        {
            var request = _mapper.Map<SendExpiryNotificationRequest>(requestApi);
            try
            {
               await _notificationsProcessor.SendBonusExpiryNotificationAsync(request, token);
               return new SendNotificationResponseApi()
               {
                   IsSuccess = true,
               };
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

        [HttpPost]
        [Route("SendBonusAllocationNotification")]
        public async Task<SendNotificationResponseApi> SendBonusAllocationNotificationAsync(SendAllocationNotificationRequestApi requestApi, CancellationToken token)
        {
            var request = _mapper.Map<SendAllocationNotificationRequest>(requestApi);
            try
            {
                await _notificationsProcessor.SendBonusAllocationNotificationAsync(request, token);
                return new SendNotificationResponseApi()
                {
                    IsSuccess = true,
                };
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

        [HttpPost]
        [Route("SendBonusPreExpiryNotification")]
        public async Task<SendNotificationResponseApi> SendBonusPreExpiryNotificationAsync(SendPreExpiryNotificationRequestApi requestApi, CancellationToken token)
        {
            var request = _mapper.Map<SendPreExpiryNotificationRequest>(requestApi);
            try
            {
                await _notificationsProcessor.SendBonusPreExpiryNotificationAsync(request, token);
                return new SendNotificationResponseApi()
                {
                    IsSuccess = true,
                };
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
    }
}