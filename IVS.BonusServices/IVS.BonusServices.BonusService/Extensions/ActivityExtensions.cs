using System.Diagnostics;
using IVS.BonusServices.BonusService.Client.Enums;

namespace IVS.BonusServices.BonusService.Extensions;

public static class ActivityExtensions
{
    private const string APPLICATION_PREFIX = "application";
    
    public static Activity? AddProductType(this Activity? activity, string productType)
    {
        activity?.SetTag($"{APPLICATION_PREFIX}.productType", productType);
        return activity;
    }

    public static Activity? AddRegulationType(this Activity? activity, string regulationType)
    {
        activity?.SetTag($"{APPLICATION_PREFIX}.regulationType", regulationType);
        return activity;
    }

    public static Activity? AddBonusType(this Activity? activity, EBonusType bonusType)
    {
        activity?.SetTag($"{APPLICATION_PREFIX}.bonusType", bonusType);
        return activity;
    }

    public static Activity? AddBonusConfigurationId(this Activity? activity, long bonusConfigurationId)
    {
        activity?.SetTag($"{APPLICATION_PREFIX}.bonusConfigurationId", bonusConfigurationId);
        return activity;
    }

    public static Activity? AddBonusConfigurationRevision(this Activity? activity, uint revision)
    {
        activity?.SetTag($"{APPLICATION_PREFIX}.revision", revision);
        return activity;
    }
}