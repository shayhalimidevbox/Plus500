namespace IVS.BonusServices.BonusService.Configuration
{
    public class FuturesServiceConfigurationOptions
    {
        public const string SectionName = "FuturesServiceConfiguration";
        public int ConcurrencyProcessing { get; set; }
        public bool AutoDeleteQueue { get; set; }
        public int MaximumMessagesLimit { get; set; }
        public string QueueName { get; set; }
        public string ExchangeName { get; set; }
    }
}
