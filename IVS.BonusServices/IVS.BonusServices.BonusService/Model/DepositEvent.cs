using IVS.Enums;

namespace IVS.BonusServices.BonusService.Model;

public class DepositEvent
{
    //TODO: do we need idempotency protection? maybe use transactionid? 
    public bool IsFirstDeposit { get; set; }
    public int UserId { get; set; }
    public long UserRoleId { get; set; }
    public EProductType ProductType { get; set; }
    public ERegulationType RegulationType { get; set; }
    public string BonusCode { get; set; }
    public int? MachineId { get; set; }
    public decimal DepositAmount { get; set; }
    public EClientType? ClientType { get; set; }
}