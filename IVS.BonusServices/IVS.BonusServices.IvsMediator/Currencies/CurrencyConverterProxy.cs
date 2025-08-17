using IVS.BLL.CurrencyConversion;
using IVS.BLL.CurrencyConversion.Api;
using IVS.CurrenciesService.Client;

namespace IVS.BonusServices.IvsMediator.Currencies
{
    public class CurrencyConverterProxy : ICurrencyConverter
    {
        private static readonly CurrencyConverterProxy Instance = new CurrencyConverterProxy();
        
        public static ICurrencyConverter GetInstance()
        {
            return Instance;
        }

        public void Init()
        {
            // Nothing to do here, CurrenciesServiceClient was initiated earlier
        }

        public void Stop() { }
        
        public decimal CurrencyConvert(decimal amount, string fromCurrencyId, string toCurrencyId)
        {
            return CurrenciesServiceClient.GetInstance().Convert(amount, fromCurrencyId, toCurrencyId);
        }

        public decimal CalcExchangeRate(decimal? amount, decimal buyPrice, decimal sellPrice, bool fromCurrencyEqualsAssetCurrency)
        {
            return CurrenciesServiceClient.GetInstance()
                .CalculateExchangeRate(amount, buyPrice, sellPrice, fromCurrencyEqualsAssetCurrency);
        }

        public InstrumentsUsedForCurrencyConversion GetInstrumentsNeededForCurrencyConversion(string fromCurrencyId,
            string toCurrencyId)
        {
            var res = CurrenciesServiceClient.GetInstance()
                .GetInstrumentsNeededForCurrencyConversion(fromCurrencyId, toCurrencyId);
            
            return new InstrumentsUsedForCurrencyConversion
            {
                InstrumentId = res.InstrumentId,
                AuxInstrumentId = res.AuxInstrumentId
            };
        }
    }
}