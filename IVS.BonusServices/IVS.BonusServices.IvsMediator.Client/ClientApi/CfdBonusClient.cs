using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IVS.BonusServices.IvsMediator.Client.ClientApi.BllCacheApi;
using IVS.BonusServices.IvsMediator.Client.ClientApi.RetentionBonusApi;
using IVS.Enums;

namespace IVS.BonusServices.IvsMediator.Client.ClientApi
{
    public interface ICfdBonusClient
    {
        Task<GetBllBonusCacheInfoResultApi> GetBonusInfoByCountryAsync(int bonusId, string countryCode, CancellationToken token);
        Task<GetBllBonusCacheTableResultApi> GetBonusTableByCountryAndOperatorAsync(string countryCode, EOperatorType operatorType, CancellationToken token);
        Task<GetBllBonusCacheWebLinkResultApi> GetBonusPageLinkByCountryAndLanguageAsync(string countryCode, string twoLetterLanguageCode, CancellationToken token);
        Task<GrantBonusResultApi> GrantOnGoingDepositBonusToCustomersAsync(int bonusId, List<int> customerIds, CancellationToken token);
        Task<GrantBonusResultApi> GrantAutomaticRetentionBonusToCustomersAsync(List<int> customerIds, CancellationToken token);
        Task<EligibleForBonusResultApi> GetCfdBonusEligibilityAsync(EligibleForBonusRequestApi requestApi,
            CancellationToken token);
    }

    public class CfdBonusClient : ICfdBonusClient
    {
        private readonly IIvsMediatorServiceClientRefit _refitClient;

        public CfdBonusClient(IIvsMediatorServiceClientRefit refitClient)
        {
            _refitClient = refitClient;
        }

        public async Task<GetBllBonusCacheInfoResultApi> GetBonusInfoByCountryAsync(int bonusId, string countryCode, CancellationToken token)
        {
            try
            {
                return await _refitClient.GetBonusInfoByCountryAsync(bonusId, countryCode, token).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                return new GetBllBonusCacheInfoResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message
                };
            }
        }
        
        public async Task<GetBllBonusCacheTableResultApi> GetBonusTableByCountryAndOperatorAsync(string countryCode, EOperatorType operatorType, CancellationToken token)
        {
            try
            {
                return await _refitClient.GetBonusTableByCountryAndOperatorAsync(countryCode, operatorType, token).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                return new GetBllBonusCacheTableResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message
                };
            }
        }
        
        public async Task<GetBllBonusCacheWebLinkResultApi> GetBonusPageLinkByCountryAndLanguageAsync(string countryCode, string twoLetterLanguageCode, CancellationToken token)
        {
            try
            {
                return await _refitClient.GetBonusPageLinkByCountryAndLanguageAsync(countryCode, twoLetterLanguageCode, token).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                return new GetBllBonusCacheWebLinkResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message
                };
            }
        }

        public async Task<GrantBonusResultApi> GrantOnGoingDepositBonusToCustomersAsync(int bonusId, List<int> customerIds, CancellationToken token)
        {
            try
            {
                return await _refitClient.GrantOnGoingDepositBonusToCustomersAsync(bonusId, customerIds, token).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                return new GrantBonusResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message
                };
            }
        }

        public async Task<GrantBonusResultApi> GrantAutomaticRetentionBonusToCustomersAsync(List<int> customerIds, CancellationToken token)
        {
            try
            {
                return await _refitClient.GrantAutomaticRetentionBonusToCustomersAsync(customerIds, token).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                return new GrantBonusResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message
                };
            }
        }

        public async Task<EligibleForBonusResultApi> GetCfdBonusEligibilityAsync(EligibleForBonusRequestApi requestApi, CancellationToken token)
        {
            try
            {
                return await _refitClient.GetCfdBonusEligibilityAsync(requestApi, token).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                return new EligibleForBonusResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message
                };
            }
        }
    }
}