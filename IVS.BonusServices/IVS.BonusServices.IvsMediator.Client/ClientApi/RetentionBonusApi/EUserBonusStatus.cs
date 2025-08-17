namespace IVS.BonusServices.IvsMediator.Client.ClientApi.RetentionBonusApi
{
    public enum EUserBonusStatus
    {
        Success = 1,
        CriteriaNotMet = 2,
        Error = 4,
        NotMatchBonus = 8,
        FraudControlFilter = 16,
        TimeZoneCriteriaNotMet = 32,
        PromotionalFlagFilter = 64,
    }
}