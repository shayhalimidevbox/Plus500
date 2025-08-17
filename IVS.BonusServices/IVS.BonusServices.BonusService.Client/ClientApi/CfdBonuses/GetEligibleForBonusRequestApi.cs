using System.ComponentModel.DataAnnotations;
using IVS.Enums;

namespace IVS.BonusServices.BonusService.Client.ClientApi.CfdBonuses;

public class GetEligibleForBonusRequestApi
{
    [Required]
    public EProductType ProductType { get; set; }
    [Required]
    public EOperatorType OperatorType { get; set; }
    public EUserRegulationStatus? RegulationStatus{ get; set; }
    [Required]
    public string CountryCode { get; set; }
    [Required]
    public bool IsApprovedProfessionalAccount { get; set; } 
}