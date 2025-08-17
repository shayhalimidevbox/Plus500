namespace IVS.BonusServices.IvsMediator.Client.ClientApi.RetentionBonusApi
{
    public class EligibleForBonusResultApi
    {
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; }
        public bool IsEligibleForBonus { get; set; }
    }
}