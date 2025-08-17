using System.Configuration;

namespace IVS.BonusServices.IvsMediator.Configuration
{
    public class MediatorServiceConfig : ConfigurationSection
    {
        public static MediatorServiceConfig GetConfig()
        {
            return ConfigurationManager.GetSection("MediatorServiceConfig") as MediatorServiceConfig;
        }

        [ConfigurationProperty("DataHubExtendedEventsExchangeName", DefaultValue = "")]
        public string DataHubExtendedEventsExchangeName => (string)base["DataHubExtendedEventsExchangeName"];

        [ConfigurationProperty("DataHubExtendedEventsQueueName", DefaultValue = "")]
        public string DataHubExtendedEventsQueueName => (string)base["DataHubExtendedEventsQueueName"];

        [ConfigurationProperty("DatahubEventsRouterRetryExchangeName", DefaultValue = "")]
        public string DatahubEventsRouterRetryExchangeName => (string)base["DatahubEventsRouterRetryExchangeName"];

        [ConfigurationProperty("DatahubEventsRouterRetryQueueName", DefaultValue = "")]
        public string DatahubEventsRouterRetryQueueName => (string)base["DatahubEventsRouterRetryQueueName"];
    }
}