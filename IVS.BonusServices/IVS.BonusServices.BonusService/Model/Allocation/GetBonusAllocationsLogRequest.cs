namespace IVS.BonusServices.BonusService.Model.Allocation;

public class GetBonusAllocationsLogRequest
{
    public long UserRoleId { get; set; }
    public DateTime From { get; set; }
    public DateTime To { get; set; }
}