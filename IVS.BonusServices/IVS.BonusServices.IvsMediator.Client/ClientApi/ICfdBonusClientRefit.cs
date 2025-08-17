using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IVS.BonusServices.IvsMediator.Client.ClientApi.BllCacheApi;
using IVS.BonusServices.IvsMediator.Client.ClientApi.RetentionBonusApi;
using IVS.Enums;
using Refit;

namespace IVS.BonusServices.IvsMediator.Client.ClientApi
{
    public interface ICfdBonusClientRefit
    {
        [Get("/CfdBonus/GetBonusInfoByCountry/{bonusId}")]
        Task<GetBllBonusCacheInfoResultApi> GetBonusInfoByCountryAsync(int bonusId, [Query] string countryCode, CancellationToken token);

        [Get("/CfdBonus/GetBonusTableByCountryAndOperator")]
        Task<GetBllBonusCacheTableResultApi> GetBonusTableByCountryAndOperatorAsync([Query] string countryCode, [Query] EOperatorType operatorType, CancellationToken token);
        
        [Get("/CfdBonus/GetBonusPageLinkByCountryAndLanguage")]
        Task<GetBllBonusCacheWebLinkResultApi> GetBonusPageLinkByCountryAndLanguageAsync([Query] string countryCode, [Query] string twoLetterLanguageCode, CancellationToken token);
        
        [Post("/CfdBonus/GetCfdBonusEligibility")]
        Task<EligibleForBonusResultApi> GetCfdBonusEligibilityAsync(EligibleForBonusRequestApi requestApi,
            CancellationToken token);
        
        [Post("/CfdBonus/GrantOnGoingDepositBonusToCustomers/{bonusId}")]
        Task<GrantBonusResultApi> GrantOnGoingDepositBonusToCustomersAsync(int bonusId, List<int> customerIds, CancellationToken token);
        
        [Post("/CfdBonus/GrantAutomaticRetentionBonusToCustomers")]
        Task<GrantBonusResultApi> GrantAutomaticRetentionBonusToCustomersAsync(List<int> customerIds, CancellationToken token);
    }
}