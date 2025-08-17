using ECommissionType = IVS.FuturesTradingServices.Enums.ECommissionType;

namespace IVS.BonusServices.BonusService.Model
{
    public class FuturesUserRoleCommissions
    {
        public long UserRoleId { get; set; }
        public long TradeId { get; set; }
        public FuturesCommission[] Commissions { get; set; } = null!;
    }
    public class FuturesCommission
    {
        public ECommissionType Type { get; set; }
        public DateTime CreationDate { get; set; }
        public decimal AmountInUsd { get; set; }
        public decimal AmountInUserCurrency { get; set; }
        public long CommissionId { get; set; }
    }
}
