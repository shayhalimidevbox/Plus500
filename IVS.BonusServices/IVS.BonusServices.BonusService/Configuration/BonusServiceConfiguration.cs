namespace IVS.BonusServices.BonusService.Configuration;

public class BonusServiceConfiguration
{
    public static readonly string SERVICE_NAME = "IVS.BonusesServices.BonusService";
    public static readonly string SERVICE_CONFIG_STORE_COLLECTION = "bonus/service";

    public const string SectionName = "BonusService";
    public SqlConnectionConfiguration SqlConnectionConfiguration { get; set; }
    public ViolationAlertConfiguration ViolationAlertConfiguration { get; set; }
}