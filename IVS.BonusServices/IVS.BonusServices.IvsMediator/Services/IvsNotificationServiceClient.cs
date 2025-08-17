using System.Threading;
using System.Threading.Tasks;
using IVS.BonusServices.IvsMediator.Models.Notifications;
using IVS.Common.Config;
using IVS.Infrastructure.Rabbit;
using IVS.NotificationService.Client.SDK.Entities;
using IVS.Infrastructure.Rabbit.Abstractions;
using IVS.Infrastructure.ServiceDiscovery;
using IVS.NotificationService.Client;
using IVS.NotificationService.Client.SDK.Commands;
using Microsoft.Extensions.Hosting;

namespace IVS.BonusServices.IvsMediator.Services
{
    public interface IIvsNotificationServiceClient
    {
        Task CreateAsync(CompositeNotificationApi compositeNotification);
        Task SendGeneralEmailFromAdminAsync(SendGeneralEmailFromAdminRequest request, CancellationToken token);
    }

    public class IvsNotificationServiceClient : IIvsNotificationServiceClient, IHostedService
    {
        private readonly IRabbitClient _rabbitClient;

        public IvsNotificationServiceClient(IRabbitClient rabbitClient)
        {
            _rabbitClient = rabbitClient;
        }

        public async Task CreateAsync(CompositeNotificationApi compositeNotification)
        {
            await NotificationServiceClient.Instance.CreateAsync(compositeNotification);
        }

        public async Task SendGeneralEmailFromAdminAsync(SendGeneralEmailFromAdminRequest request, CancellationToken token)
        {
            await NotificationServiceClient.Instance.SendUnmanagedSystemMailAsync(new UnmanagedSystemMailCommandApi
            {
                From = CommonConfig.GetConfig().AdminMailsFromEmail,
                To = request.EmailAddresses,
                Subject = request.Subject,
                HtmlBody = request.Body,
            }, token);
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            NotificationServiceClient.Instance.Initialize(ServiceDiscoveryClient.Instance, RabbitClient.Instance);
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}