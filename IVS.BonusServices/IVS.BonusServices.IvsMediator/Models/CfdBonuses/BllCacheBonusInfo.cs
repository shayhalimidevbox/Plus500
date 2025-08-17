namespace IVS.BonusServices.IvsMediator.Models.CfdBonuses
{
    public class BllCacheBonusInfo
    {
        public int BonusId { get; set; }
        public string BonusCode { get; set; }
        public decimal? RequiredVolume { get; set; }
        public string CurrencyId { get; set; }
        public decimal BonusAmount { get; set; }
        public decimal? MinDepositAmount { get; set; }
        public string FormattedBonusAmount { get; set; }
        public string FormattedTradingPoints { get; set; }
        public string FormattedMinDepositAmount { get; set; }
    }
}