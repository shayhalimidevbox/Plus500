
using System.Net.Http;

namespace IVS.BonusServices.IvsMediator.Client.ClientApi
{
    public interface IIvsMediatorServiceClient
    {
        ICfdBonusClient CfdBonuses { get; set; }
        INotificationsClient Notifications { get; set; }
        IHealthClient Health { get; set; }
    }

    public class IvsMediatorServiceClient : IIvsMediatorServiceClient
    {
        public ICfdBonusClient CfdBonuses { get; set; }
        public INotificationsClient Notifications { get; set; }
        public IHealthClient Health { get; set; }

        public IvsMediatorServiceClient(IIvsMediatorServiceClientRefit refitClient, IHttpClientFactory httpClientFactory)
        {
            CfdBonuses = new CfdBonusClient(refitClient);
            Notifications = new NotificationsClient(refitClient);
            Health = new HealthClient(httpClientFactory.CreateClient(nameof(IIvsMediatorServiceClient)));
        }
    }
}
