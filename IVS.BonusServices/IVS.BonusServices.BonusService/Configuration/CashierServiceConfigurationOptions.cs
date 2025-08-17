namespace IVS.BonusServices.BonusService.Configuration;

public class CashierServiceConfigurationOptions
{
    public const string SectionName = "CashierServiceConfiguration";
    public int ConcurrencyProcessing { get; set; }
    public bool AutoDeleteQueue { get; set; }
    public int MaximumMessagesLimit { get; set; }
    public string QueueName { get; set; }
}