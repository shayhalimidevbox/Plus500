using IVS.Enums;

namespace IVS.BonusServices.IvsMediator.Client.ClientApi.RetentionBonusApi
{
    public class EligibleForBonusRequestApi
    {
        public EProductType ProductType { get; set; }
        public EOperatorType OperatorType { get; set; }
        public EUserRegulationStatus? RegulationStatus{ get; set; }
        public string CountryCode { get; set; }
        public bool IsApprovedProfessionalAccount { get; set; } 
    }
}