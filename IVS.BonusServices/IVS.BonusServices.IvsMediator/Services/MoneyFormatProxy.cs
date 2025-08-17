using System.Globalization;
using IVS.BLL.Common;
using IVS.BLL.MoneyFormat;
using IVS.Common.Interfaces.Instruments;
using IVS.CommonLib;
using IVS.CurrenciesService.Client;
using Consts = IVS.CurrenciesService.Client.Consts;

namespace IVS.BonusServices.IvsMediator.Services
{

    public class MoneyFormatProxy : IMoneyFormat
    {
        public static MoneyFormatProxy Instance { get; } = new MoneyFormatProxy();

        private static bool ShouldUseNewMoneyFormat => MoneyFormatManager.Instance.ShouldUseNewMoneyFormat;

        public string Format(decimal? amount, string currencyId, CultureInfo cultureInfo,
            int precision = Consts.DEFAULT_MONEY_FORMAT_PRECISION, bool handleRtl = false)
        {
            if (ShouldUseNewMoneyFormat)
                return CurrenciesServiceClient.GetInstance()
                    .Format(amount, currencyId, cultureInfo, precision, handleRtl);

            return BLLUtils.MoneyFormat(amount, currencyId, cultureInfo, precision, handleRtl);
        }

        public string Format(decimal? amount, string currencyId, string userCultureName,
            int precision = Consts.DEFAULT_MONEY_FORMAT_PRECISION)
        {
            if (ShouldUseNewMoneyFormat)
                return CurrenciesServiceClient.GetInstance()
                    .Format(amount, currencyId, userCultureName, precision);

            return BLLUtils.MoneyFormat(amount, currencyId, userCultureName, precision);
        }

        public string FormatByCurrencyIdWithRounding(decimal? amount, string currencyId)
        {
            if (ShouldUseNewMoneyFormat)
                return CurrenciesServiceClient.GetInstance()
                    .FormatByCurrencyIdWithRounding(amount, currencyId);

            return BLLUtils.MoneyFormatByCurrencyIdWithRounding(amount, currencyId);
        }

        public string FormatByCountryCode(decimal? amount, string currencyId, string countryCode, int? precision = null)
        {
            if (ShouldUseNewMoneyFormat)
                return CurrenciesServiceClient.GetInstance()
                    .FormatByCountryCode(amount, currencyId, countryCode, precision);

            return BLLUtils.MoneyFormatByCountryCode(amount, currencyId, countryCode, precision);
        }

        public string FormatWithConversion(decimal? amount, string fromCurrencyId, string toCurrencyId, string userCultureName = null)
        {
            if (ShouldUseNewMoneyFormat)
                return CurrenciesServiceClient.GetInstance()
                    .FormatWithConversion(amount, fromCurrencyId, toCurrencyId, userCultureName);

            return BLLUtils.MoneyFormatWithConversion(amount, fromCurrencyId, toCurrencyId, userCultureName);
        }

        public string FormatInstrumentAmount(decimal? amount, string assetCurrencyID, EInstrumentAssetType? assetType)
        {
            if (amount == null)
            {
                return string.Empty;
            }

            if (assetCurrencyID != null)
            {
                return FormatByCountryCode(amount, assetCurrencyID, null);
            }

            return amount.ToStringFormatted() + " " + assetType;
        }
    }
}