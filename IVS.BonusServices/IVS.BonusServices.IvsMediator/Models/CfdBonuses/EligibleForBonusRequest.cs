using IVS.Enums;

namespace IVS.BonusServices.IvsMediator.Models.CfdBonuses
{
    public class EligibleForBonusRequest
    {
        public EProductType ProductType { get; set; }
        public EOperatorType OperatorType { get; set; }
        public EUserRegulationStatus? RegulationStatus{ get; set; }
        public string CountryCode { get; set; }
        public bool IsApprovedProfessionalAccount { get; set; } 
    }
}