using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using IVS.BLL.Bonus;
using IVS.BLL.Cashier;
using IVS.BLL.Common;
using IVS.BLL.CurrencyConversion;
using IVS.BLL.Instruments;
using IVS.BLL.MainSite;
using IVS.BLL.MoneyFormat;
using IVS.BLL.Web.ClientPagesResolver;
using IVS.BonusServices.IvsMediator.Client.ClientApi.RetentionBonusApi;
using IVS.BonusServices.IvsMediator.Currencies;
using IVS.BonusServices.IvsMediator.Models.CfdBonuses;
using IVS.Common.Interfaces.Cashier;
using IVS.CommonLib;
using IVS.DAL;
using IVS.Enums;

namespace IVS.BonusServices.IvsMediator.Services
{
    public interface ICfdBonusService
    {
        BllCacheBonusInfo GetBonusInfoByCountry(int bonusId, string countryCode);
        List<BllCacheBonusTableRecord> GetBonusTableByCountryAndOperator(string countryCode, EOperatorType operatorType);
        string GetBonusPageLinkByCountryAndLanguage(string countryCode, string twoLetterLanguageCode);
        List<BonusGrantedResult> GrantOnGoingDepositBonusToCustomers(int bonusId, List<int> customerIds);
        List<BonusGrantedResult> GrantAutomaticRetentionBonusToCustomers(List<int> customerIds);
        bool GetCfdBonusEligibility(EligibleForBonusRequest request);
    }
    
    public class CfdBonusService : ICfdBonusService
    {
        private readonly IMoneyFormat _moneyFormat;
        private readonly ICurrencyConverter _currencyConverter;

        public CfdBonusService(IMoneyFormat moneyFormat, ICurrencyConverter currencyConverter)
        {
            _moneyFormat = moneyFormat;
            _currencyConverter = currencyConverter;
        }
        public BllCacheBonusInfo GetBonusInfoByCountry(int bonusId, string countryCode)
        {
            var countryInfo = BLLCache.GetCountryInfo(countryCode);
            var currencyId = countryInfo.Currency.CurrencyID;

            var bonus = BLLCache.GetBonusesData()
                .Where(b => b.Bonus.IsEnabled && b.Bonus.BonusID == bonusId)
                .Select(b => b.BonusCurrencies.Where(bc => bc.CurrencyID == currencyId)
                    .Select(bc => new SlimBonusInfo
                    {
                        BonusAmount = bc.BonusAmount, MinDepositAmount = b.Bonus.MinDepositAmount,
                        BonusCode = b.Bonus.BonusCode, RequiredVolume = b.Bonus.RequiredVolume
                    })
                    .FirstOrDefault())
                .FirstOrDefault();

            if (bonus is null)
                return null;
            
            // Format properties according to the country's culture
            var formattedTradingPoints = bonus.RequiredVolume.HasValue
                ? ((int)bonus.RequiredVolume.Value).ToString(CultureInfo.InvariantCulture)
                : string.Empty;
            
            var formatBonusAmount = _moneyFormat.Format(bonus.BonusAmount, currencyId, countryInfo.Country.Culture, 0);
            
            var formattedMinDepositAmount = FormattedMinDepositAmountForCountryInfo(bonus, countryInfo);

            return new BllCacheBonusInfo
            {
                BonusId = bonusId,
                CurrencyId = currencyId,
                BonusCode = bonus.BonusCode,
                RequiredVolume = bonus.RequiredVolume,
                BonusAmount = bonus.BonusAmount,
                MinDepositAmount = bonus.MinDepositAmount,
                FormattedTradingPoints = formattedTradingPoints,
                FormattedBonusAmount = formatBonusAmount,
                FormattedMinDepositAmount = formattedMinDepositAmount,
            };
        }

        public List<BllCacheBonusTableRecord> GetBonusTableByCountryAndOperator(string countryCode, EOperatorType operatorType)
        {
            var countryInfo = BLLCache.GetCountryInfo(countryCode);
            var currencyId = countryInfo.Currency.CurrencyID;
            var depositScreenDeepLink = new ClientPagesDeepLinksBuilder((IVS.Common.Interfaces.EProductType)EProductType.CFD).ResolveDeposit();
            
            var bonusValues = Cashier.GetFirstDepositBonuses((IVS.Common.Interfaces.EOperatorType)operatorType, currencyId)?.OrderBy(b => b.Amount).ToArray();

            var bonusTable = new List<BllCacheBonusTableRecord>();
            
            if (bonusValues is null || !bonusValues.Any()) 
                return bonusTable;

            bonusTable.AddRange(
                from bonus in bonusValues
                let minDepositInCurrency = _moneyFormat.Format(bonus.MinDepositInCurrency, currencyId, countryInfo.Country.Culture, 0)
                let amount = _moneyFormat.Format(bonus.Amount, currencyId, countryInfo.Country.Culture, 0)
                select new BllCacheBonusTableRecord
                {
                    FormattedMinDepositInCurrency = minDepositInCurrency,
                    FormattedBonusAmount = amount,
                    BonusCode = bonus.BonusCode,
                    DepositScreenDeepLink = depositScreenDeepLink
                }
            );

            return bonusTable;
        }

        public string GetBonusPageLinkByCountryAndLanguage(string countryCode, string twoLetterLanguageCode)
        {
            return MainSiteClient.Instance.PagesResolver.ResolveBonus(new ResolvePageDefaultArgs { TwoLettersLanguageCode = twoLetterLanguageCode, CountryCode = countryCode});
        }

        public List<BonusGrantedResult> GrantOnGoingDepositBonusToCustomers(int bonusId, List<int> customerIds)
        {
            var eventType = (EBonusEvent?)BLLCache.GetBonusesData()
                ?.Where(b => b.Bonus.IsEnabled && b.Bonus.BonusID == bonusId)
                .Select(b => (int?)b.Bonus.EventType).FirstOrDefault();

            return eventType == EBonusEvent.OngoingDeposit
                ? GrantOngoingDeposit(bonusId, customerIds)
                : new List<BonusGrantedResult>();
        }
     
        public bool GetCfdBonusEligibility(EligibleForBonusRequest  request)
        {
                 return BonusUtils.IsBonusAvailable((IVS.Common.Interfaces.EOperatorType)request.OperatorType, request.CountryCode, (IVS.Common.Interfaces.EUserRegulationStatus?)request.RegulationStatus , request.IsApprovedProfessionalAccount);
        }

        public List<BonusGrantedResult> GrantAutomaticRetentionBonusToCustomers(List<int> customerIds)
        {
            var customerIdToLatestUserIdMap = MapCustomerIdToLatestUserId(customerIds);
            
            var res = new List<BonusGrantedResult>();

            try
            {
                var grantResults = CashierServiceClient.GetInstance().TryCreateRetentionBonus(customerIdToLatestUserIdMap.Values.ToArray());
                
                foreach (var customerId in customerIds)
                {
                    if (!customerIdToLatestUserIdMap.TryGetValue(customerId, out var userId))
                        userId = customerId;

                    var userGrantStatus = grantResults.FirstOrDefault(r => r.UserId == userId);
                    
                    var grantResult = new BonusGrantedResult
                    {
                        CustomerId = customerId,
                        UserId = userId,
                        GivenBonusId = userGrantStatus?.GivenBonusId ?? 0,
                        Status = userGrantStatus != null ? (EUserBonusStatus)userGrantStatus.Status : EUserBonusStatus.Error
                    };

                    res.Add(grantResult);
                }
            }
            catch (Exception)
            {
                foreach (var customerId in customerIds)
                {
                    if (!customerIdToLatestUserIdMap.TryGetValue(customerId, out var userId))
                        userId = customerId;
                    
                    var grantResult = new BonusGrantedResult
                    {
                        CustomerId = customerId,
                        UserId = userId,
                        GivenBonusId = 0,
                        Status = EUserBonusStatus.Error
                    };

                    res.Add(grantResult);
                }
            }
            
            return res;
        }

        private static List<BonusGrantedResult> GrantOngoingDeposit(int bonusId, List<int> customerIds)
        {
            var customerIdToLatestUserIdMap = MapCustomerIdToLatestUserId(customerIds);

            var res = new List<BonusGrantedResult>();

            foreach (var customerId in customerIds)
            {
                if (!customerIdToLatestUserIdMap.TryGetValue(customerId, out var userId))
                    userId = customerId;

                var grantResult = new BonusGrantedResult
                {
                    CustomerId = customerId,
                    UserId = userId,
                    GivenBonusId = bonusId
                };

                try
                {
                    DepositBonusMgr.Instance.GrantBonusMembership(EBonusEvent.OngoingDeposit, userId, bonusId);
                    grantResult.Status = EUserBonusStatus.Success;
                }
                catch (Exception)
                {
                    grantResult.Status = EUserBonusStatus.Error;
                }
                finally
                {
                    res.Add(grantResult);
                }
            }

            return res;
        }

        private static Dictionary<int, int> MapCustomerIdToLatestUserId(ICollection<int> customerIds)
        {
            return IVSReadOnlyDataCtxMgr.GetInstance().InvokeNoLockRead(ctx =>
                    from u in ctx.Users
                    where customerIds.Contains((int)u.CustomerID)
                    group u by u.CustomerID
                    into g
                    where g.Any()
                    select new
                    {
                        CustomerId = (int)g.Key,
                        UserId = g.Any() ? g.Max(u => u.UserID) : (int)g.Key
                    })
                .ToDictionary(
                    kvp => kvp.CustomerId,
                    kvp => kvp.UserId
                );
        }

        private string FormattedMinDepositAmountForCountryInfo(SlimBonusInfo slimBonus, BLLCache.CountryInfo countryInfo)
        {
            var currencyId = countryInfo.Currency.CurrencyID;

            var convertedMinDepositAmount = slimBonus.MinDepositAmount.HasValue
                ? _currencyConverter.CurrencyConvert((decimal)slimBonus.MinDepositAmount, BLLUtils.CURRENCY_ID_USD, currencyId)
                : 0;

            var beautifyMinDeposit = CommonUtils.BeautifyNumberRoundedUp(convertedMinDepositAmount);

            return _moneyFormat.Format(beautifyMinDeposit, currencyId, countryInfo.Country.Culture, 0);
        }
    }

    internal class SlimBonusInfo
    {
        public decimal BonusAmount { get; set; }
        public decimal? MinDepositAmount { get; set; }
        public string BonusCode { get; set; }
        public decimal? RequiredVolume { get; set; }
    }
}