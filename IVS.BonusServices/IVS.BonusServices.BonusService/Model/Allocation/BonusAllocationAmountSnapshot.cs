using IVS.BonusServices.BonusService.Client.Enums;

namespace IVS.BonusServices.BonusService.Model.Allocation;

public class BonusAllocationAmountSnapshot
{
    public decimal RemainingAmountInUserCurrency {get;set;}
    public EBonusAllocationStatus Status {get;set;}
    public DateTime LastModificationDate {get;set;}
}