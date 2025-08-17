namespace IVS.BonusServices.BonusService.Model.CfdBonuses;

public class GetEligibleForBonusResult
{
    public bool IsSuccess { get; set; }
    public bool IsEligibleForBonus { get; set; }
    public string? ErrorMessage { get; set; }
}