using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using IVS.BonusServices.IvsMediator.Client.ClientApi;
using IVS.BonusServices.IvsMediator.Client.ClientApi.BllCacheApi;
using IVS.BonusServices.IvsMediator.Client.ClientApi.RetentionBonusApi;
using IVS.BonusServices.IvsMediator.Common;
using IVS.BonusServices.IvsMediator.Models.CfdBonuses;
using IVS.BonusServices.IvsMediator.Services;
using IVS.CommonLib;
using IVS.Enums;
using Microsoft.Extensions.Logging;

namespace IVS.BonusServices.IvsMediator.Controllers
{
    [RoutePrefix("CfdBonus")]
    public class CfdBonusController : ApiController, ICfdBonusClientRefit
    {
        private readonly ICfdBonusService _cfdBonusService;
        private readonly ApiMapper _mapper;
        private readonly ILogger<CfdBonusController> _logger;

        public CfdBonusController(ICfdBonusService cfdBonusService, ApiMapper mapper, ILogger<CfdBonusController> logger)
        {
            _cfdBonusService = cfdBonusService;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet]
        [Route("GetBonusInfoByCountry/{bonusId}")]
        public Task<GetBllBonusCacheInfoResultApi> GetBonusInfoByCountryAsync(int bonusId, string countryCode, CancellationToken token)
        {
            try
            {
                var bonusInfo = _cfdBonusService.GetBonusInfoByCountry(bonusId, countryCode);

                var response = _mapper.Map<BllCacheBonusInfoApi>(bonusInfo);

                return Task.FromResult(new GetBllBonusCacheInfoResultApi
                {
                    IsSuccess = response != null,
                    Output = response
                });
            }
            catch (Exception e)
            {
                return Task.FromResult(new GetBllBonusCacheInfoResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message
                });
            }
        }

        [HttpGet]
        [Route("GetBonusTableByCountryAndOperator")]
        public Task<GetBllBonusCacheTableResultApi> GetBonusTableByCountryAndOperatorAsync(string countryCode, EOperatorType operatorType, CancellationToken token)
        {
            try
            {
                var res = _cfdBonusService.GetBonusTableByCountryAndOperator(countryCode, operatorType);
                
                var response = res.Select(r => _mapper.Map<BllCacheBonusTableRecordApi>(r)).ToList();

                return Task.FromResult(new GetBllBonusCacheTableResultApi
                {
                    IsSuccess = res.Any(),
                    Output = response
                });
            }
            catch (Exception e)
            {
                return Task.FromResult(new GetBllBonusCacheTableResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message
                });
            }
        }

        [HttpGet]
        [Route("GetBonusPageLinkByCountryAndLanguage")]
        public Task<GetBllBonusCacheWebLinkResultApi> GetBonusPageLinkByCountryAndLanguageAsync(string countryCode, string twoLetterLanguageCode, CancellationToken token)
        {
            try
            {
                var res = _cfdBonusService.GetBonusPageLinkByCountryAndLanguage(countryCode, twoLetterLanguageCode);

                return Task.FromResult(new GetBllBonusCacheWebLinkResultApi()
                {
                    IsSuccess = !res.IsNullOrEmpty(),
                    Output = res
                });
            }
            catch (Exception e)
            {
                return Task.FromResult(new GetBllBonusCacheWebLinkResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message
                });
            }
        }
        
        [HttpPost]
        [Route("GrantOnGoingDepositBonusToCustomers/{bonusId}")]
        public Task<GrantBonusResultApi> GrantOnGoingDepositBonusToCustomersAsync(int bonusId, List<int> customerIds, CancellationToken token)
        {
            try
            {
                var res = _cfdBonusService.GrantOnGoingDepositBonusToCustomers(bonusId, customerIds);
                var mappedResponse = res.Select(r => _mapper.Map<BonusGrantedInfoApi>(r)).ToList();

                return Task.FromResult(new GrantBonusResultApi
                {
                    IsSuccess = mappedResponse.Any(),
                    Output = mappedResponse
                });
            }
            catch (Exception e)
            {
                return Task.FromResult(new GrantBonusResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message
                });
            }
        }

        [HttpPost]
        [Route("GrantAutomaticRetentionBonusToCustomers")]
        public Task<GrantBonusResultApi> GrantAutomaticRetentionBonusToCustomersAsync(List<int> customerIds, CancellationToken token)
        {
            try
            {
                var res = _cfdBonusService.GrantAutomaticRetentionBonusToCustomers(customerIds);
                var mappedResponse = res.Select(r => _mapper.Map<BonusGrantedInfoApi>(r)).ToList();

                return Task.FromResult(new GrantBonusResultApi
                {
                    IsSuccess = mappedResponse.Any(),
                    Output = mappedResponse
                });
            }
            catch (Exception e)
            {
                return Task.FromResult(new GrantBonusResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message
                });
            }
        }

        [HttpPost]
        [Route("GetCfdBonusEligibility")]
        public Task<EligibleForBonusResultApi> GetCfdBonusEligibilityAsync(EligibleForBonusRequestApi requestApi,
            CancellationToken token)
        {
            try
            {
                var request = _mapper.Map<EligibleForBonusRequest>(requestApi);
                var res = _cfdBonusService.GetCfdBonusEligibility(request);
                return Task.FromResult(new EligibleForBonusResultApi
                {
                    IsSuccess = true,
                    IsEligibleForBonus = res
                });
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"Failed to check bonus eligibility. Exception during {nameof(GetCfdBonusEligibilityAsync)}");
                
                return Task.FromResult(new EligibleForBonusResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message
                });
            }
        }

    }
}