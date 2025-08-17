using IVS.Enums;

namespace IVS.BonusServices.BonusService.Model.CfdBonuses;

public class GetEligibleForBonusRequest
{
    public EProductType ProductType { get; set; }
    public EOperatorType OperatorType { get; set; }
    public EUserRegulationStatus? RegulationStatus{ get; set; }
    public string CountryCode { get; set; } = null!;
    public bool IsApprovedProfessionalAccount { get; set; } 
}