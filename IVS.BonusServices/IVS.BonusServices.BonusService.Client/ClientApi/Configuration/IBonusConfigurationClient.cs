using Refit;
using System.Net.Http;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using IVS.BonusServices.BonusService.Client.ClientApi.CfdBonuses;
using IVS.BonusServices.BonusService.Client.Enums;
using IVS.Enums;

namespace IVS.BonusServices.BonusService.Client.ClientApi.Configuration;

public interface IBonusConfigurationClientRefit
{
    [Post("/BonusConfiguration/Create")]
    Task<CreateBonusConfigurationResultApi> CreateAsync([Body] CreateBonusConfigurationRequestApi requestApi, CancellationToken token);

    [Post("/BonusConfiguration/Update")]
    Task<UpdateBonusConfigurationResultApi> UpdateAsync([Body] UpdateBonusConfigurationRequestApi requestApi, CancellationToken token);
    [Post("/BonusConfiguration/GetFiltered")]
    Task<GetBonusConfigurationsFilteredResultApi> GetFilteredAsync([Body] GetBonusConfigurationsFilteredRequestApi requestApi, CancellationToken token);
        
    [Get("/BonusConfiguration/GetCfdBonusInfoByCountryCode/{bonusId}")]
    Task<GetBonusInfoResultApi> GetCfdBonusInfoByCountryCodeAsync(int bonusId, [Query] string countryCode, CancellationToken token);
    [Get("/BonusConfiguration/GetCfdBonusTableByCountryAndOperator")]
    Task<GetBonusTableResultApi> GetCfdBonusTableByCountryAndOperatorAsync([Query] string countryCode, [Query] EOperatorType operatorType, CancellationToken token);
    [Get("/BonusConfiguration/GetCfdBonusPageLinkByCountryAndLanguage")]
    Task<GetBonusPageLinkResultApi> GetCfdBonusPageLinkByCountryAndLanguageAsync([Query] string countryCode, [Query] string twoLetterLanguageCode, CancellationToken token);
}

public interface IBonusConfigurationClient
{
    Task<CreateBonusConfigurationResultApi> CreateAsync(CreateBonusConfigurationRequestApi requestApi,
        CancellationToken token);

    Task<UpdateBonusConfigurationResultApi> UpdateAsync(UpdateBonusConfigurationRequestApi requestApi,
        CancellationToken token);

    Task<GetBonusConfigurationsFilteredResultApi> GetFilteredAsync(GetBonusConfigurationsFilteredRequestApi requestApi, CancellationToken token);
    Task<GetBonusInfoResultApi> GetCfdBonusInfoByCountryCodeAsync(GetBonusInfoRequestApi requestApi, CancellationToken token);
    Task<GetBonusTableResultApi> GetCfdBonusTableByCountryAndOperatorAsync(GetBonusTableRequestApi requestApi, CancellationToken token);
    Task<GetBonusPageLinkResultApi> GetCfdBonusPageLinkByCountryAndLanguageAsync(GetBonusPageLinkRequestApi requestApi, CancellationToken token);
}

public class BonusConfigurationClient : IBonusConfigurationClient
{
    private readonly IBonusConfigurationClientRefit _bonusConfigurationClientRefit;

    public BonusConfigurationClient(IBonusConfigurationClientRefit bonusConfigurationClientRefit)
    {
            _bonusConfigurationClientRefit = bonusConfigurationClientRefit;
        }

    public async Task<CreateBonusConfigurationResultApi> CreateAsync(CreateBonusConfigurationRequestApi requestApi,
        CancellationToken token)
    {
            try
            {
                return await _bonusConfigurationClientRefit.CreateAsync(requestApi, token).ConfigureAwait(false);
            }
            catch (ValidationApiException validationException)
            {
                return new CreateBonusConfigurationResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = validationException.Content?.Errors.Keys.FirstOrDefault(),
                    ErrorType = ECreateBonusConfigurationErrorType.ValidationError
                };
            }
            catch (Exception e) when (e is TaskCanceledException || e is HttpRequestException)
            {
                return new CreateBonusConfigurationResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message,
                    ErrorType = ECreateBonusConfigurationErrorType.ConnectivityError
                };
            }
            catch (Exception e)
            {
                return new CreateBonusConfigurationResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message,
                    ErrorType = ECreateBonusConfigurationErrorType.UnexpectedError
                };
            }
        }

    public async Task<UpdateBonusConfigurationResultApi> UpdateAsync(UpdateBonusConfigurationRequestApi requestApi,
        CancellationToken token)
    {
            try
            {
                return await _bonusConfigurationClientRefit.UpdateAsync(requestApi, token).ConfigureAwait(false);
            }
            catch (ValidationApiException validationException)
            {
                return new UpdateBonusConfigurationResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = validationException.Content?.Errors.Keys.FirstOrDefault(),
                    ErrorType = EUpdateBonusConfigurationErrorType.ValidationError
                };
            }
            catch (Exception e) when (e is TaskCanceledException || e is HttpRequestException)
            {
                return new UpdateBonusConfigurationResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message,
                    ErrorType = EUpdateBonusConfigurationErrorType.ConnectivityError
                };
            }
            catch (Exception e)
            {
                return new UpdateBonusConfigurationResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message,
                    ErrorType = EUpdateBonusConfigurationErrorType.UnexpectedError
                };
            }
        }

    public async Task<GetBonusConfigurationsFilteredResultApi> GetFilteredAsync(GetBonusConfigurationsFilteredRequestApi requestApi, CancellationToken token)
    {
            try
            {
                return await _bonusConfigurationClientRefit.GetFilteredAsync(requestApi, token).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                return new GetBonusConfigurationsFilteredResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message
                };
            }
        }

    public async Task<GetBonusInfoResultApi> GetCfdBonusInfoByCountryCodeAsync(GetBonusInfoRequestApi requestApi, CancellationToken token)
    {
            try
            {
                return await _bonusConfigurationClientRefit
                    .GetCfdBonusInfoByCountryCodeAsync(requestApi.BonusId, requestApi.CountryCode, token)
                    .ConfigureAwait(false);
            }
            catch (Exception e)
            {
                return new GetBonusInfoResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message
                };
            }
        }

    public async Task<GetBonusTableResultApi> GetCfdBonusTableByCountryAndOperatorAsync(GetBonusTableRequestApi requestApi, CancellationToken token)
    {
            try
            {
                return await _bonusConfigurationClientRefit
                    .GetCfdBonusTableByCountryAndOperatorAsync(requestApi.CountryCode, requestApi.OperatorType, token)
                    .ConfigureAwait(false);
            }
            catch (Exception e)
            {
                return new GetBonusTableResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message
                };
            }
        }

    public async Task<GetBonusPageLinkResultApi> GetCfdBonusPageLinkByCountryAndLanguageAsync(GetBonusPageLinkRequestApi requestApi, CancellationToken token)
    {
            try
            {
                return await _bonusConfigurationClientRefit
                    .GetCfdBonusPageLinkByCountryAndLanguageAsync(requestApi.CountryCode, requestApi.TwoLetterLanguageCode, token)
                    .ConfigureAwait(false);
            }
            catch (Exception e)
            {
                return new GetBonusPageLinkResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = e.Message
                };
            }
        }
}