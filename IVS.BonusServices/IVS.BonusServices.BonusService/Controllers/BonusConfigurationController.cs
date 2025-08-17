using System.Diagnostics;
using AutoMapper;
using IVS.BonusServices.BonusService.Client.ClientApi.CfdBonuses;
using IVS.BonusServices.BonusService.Client.ClientApi.Configuration;
using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Extensions;
using IVS.BonusServices.BonusService.Model.Configuration;
using IVS.BonusServices.BonusService.Services;
using IVS.Enums;
using IVS.Logging;
using Microsoft.AspNetCore.Mvc;

namespace IVS.BonusServices.BonusService.Controllers;

[ApiController]
[Route("[controller]")]
public class BonusConfigurationController : ControllerBase
{
    private readonly IBonusConfigurationService _bonusConfigurationService;
    private readonly ICfdBonusInfoService _cfdBonusInfoService;
    private readonly IMapper _mapper;
    private readonly ILogger<BonusConfigurationController> _logger;

    public BonusConfigurationController(IBonusConfigurationService configurationService, ICfdBonusInfoService cfdBonusInfoService, IMapper mapper, ILogger<BonusConfigurationController> logger)
    {
        _bonusConfigurationService = configurationService;
        _cfdBonusInfoService = cfdBonusInfoService;
        _mapper = mapper;
        _logger = logger;
    }

    [HttpPost]
    [Route("Create")]
    public async Task<CreateBonusConfigurationResultApi> CreateAsync(
        [FromBody] CreateBonusConfigurationRequestApi requestApi, CancellationToken token)
    {
        Activity.Current
            .AddBonusType(requestApi.BonusType);
        var request = _mapper.Map<CreateBonusConfigurationRequest>(requestApi);
        try
        {
            var result = await _bonusConfigurationService.CreateAsync(request, token);
            return _mapper.Map<CreateBonusConfigurationResultApi>(result);
        }
        catch (Exception e)
        {
            Activity.Current.AddExceptionAsError(e);
            _logger.LogError(StructuredLog
                .Message("Failed")
                .AddException(e));
            return new CreateBonusConfigurationResultApi()
            {
                IsSuccess = false,
                ErrorType = ECreateBonusConfigurationErrorType.UnexpectedError,
                ErrorMessage = e.Message
            };
        }
    }

    [HttpPost]
    [Route("Update")]
    public async Task<UpdateBonusConfigurationResultApi> UpdateAsync(
        [FromBody] UpdateBonusConfigurationRequestApi requestApi, CancellationToken token)
    {
        Activity.Current.AddBonusConfigurationId(requestApi.BonusConfigurationId)
            .AddBonusConfigurationRevision(requestApi.CurrentRevision);
        var request = _mapper.Map<UpdateBonusConfigurationRequest>(requestApi);
        try
        {
            var result = await _bonusConfigurationService.UpdateAsync(request, token);
            return _mapper.Map<UpdateBonusConfigurationResultApi>(result);
        }
        catch (Exception e)
        {
            Activity.Current.AddExceptionAsError(e);
            _logger.LogError(StructuredLog
                .Message("Failed")
                .AddException(e));
            return new UpdateBonusConfigurationResultApi()
            {
                IsSuccess = false,
                ErrorType = EUpdateBonusConfigurationErrorType.UnexpectedError,
                ErrorMessage = e.Message
            };
        }
    }

    [HttpPost]
    [Route("GetFiltered")]
    public async Task<GetBonusConfigurationsFilteredResultApi> GetFilteredAsync([FromBody] GetBonusConfigurationsFilteredRequestApi requestApi,
        CancellationToken token)
    {
        Activity.Current.AddRegulationType(requestApi.RegulationType?.ToString() ?? "all")
            .AddProductType(requestApi.ProductType?.ToString() ?? "all");
        var request = _mapper.Map<GetBonusConfigurationsFilteredRequest>(requestApi);
        try
        {
            var bonusConfigurations = await _bonusConfigurationService.GetFilteredAsync(request, token);
            return new GetBonusConfigurationsFilteredResultApi()
            {
                IsSuccess = true,
                Output = _mapper.Map<List<BonusConfigurationApi>>(bonusConfigurations)
            };
        }
        catch (Exception e)
        {
            Activity.Current.AddExceptionAsError(e);
            _logger.LogError(StructuredLog
                .Message("Failed")
                .AddException(e));
            return new GetBonusConfigurationsFilteredResultApi()
            {
                IsSuccess = false,
                ErrorMessage = e.Message
            };
        }
    }
    
    [HttpGet]
    [Route("GetCfdBonusInfoByCountryCode/{bonusId:int}")]
    public async Task<GetBonusInfoResultApi> GetCfdBonusInfoByCountryCodeAsync(int bonusId, [FromQuery] string countryCode, CancellationToken token)
    {
        try
        {
            var bonusInfo = await _cfdBonusInfoService.GetCfdBonusInfoByCountryCodeAsync(bonusId, countryCode, token);
            
            return new GetBonusInfoResultApi
            {
                IsSuccess = true,
                Output = bonusInfo
            };
        }
        catch (Exception e)
        {
            Activity.Current.AddExceptionAsError(e);
            _logger.LogError(StructuredLog.Message("Failed").AddException(e));
            
            return new GetBonusInfoResultApi
            {
                IsSuccess = false,
                ErrorMessage = e.Message
            };
        }
    }
    
    [HttpGet]
    [Route("GetCfdBonusTableByCountryAndOperator")]
    public async Task<GetBonusTableResultApi> GetCfdBonusTableByCountryAndOperatorAsync([FromQuery] string countryCode, [FromQuery] EOperatorType operatorType, CancellationToken token)
    {
        try
        {
            var bonusTable = await _cfdBonusInfoService.GetCfdBonusTableByCountryAndOperatorAsync(countryCode, operatorType, token);
            
            return new GetBonusTableResultApi
            {
                IsSuccess = true,
                Output = bonusTable
            };
        }
        catch (Exception e)
        {
            Activity.Current.AddExceptionAsError(e);
            _logger.LogError(StructuredLog.Message("Failed").AddException(e));
            
            return new GetBonusTableResultApi
            {
                IsSuccess = false,
                ErrorMessage = e.Message
            };
        }
    }
    
    [HttpGet]
    [Route("GetCfdBonusPageLinkByCountryAndLanguage")]
    public async Task<GetBonusPageLinkResultApi> GetCfdBonusPageLinkByCountryAndLanguageAsync([FromQuery] string countryCode, [FromQuery] string twoLetterLanguageCode, CancellationToken token)
    {
        try
        {
            var link = await _cfdBonusInfoService.GetCfdBonusPageLinkByCountryAndLanguageAsync(countryCode, twoLetterLanguageCode, token);
            
            return new GetBonusPageLinkResultApi
            {
                IsSuccess = true,
                Output = link
            };
        }
        catch (Exception e)
        {
            Activity.Current.AddExceptionAsError(e);
            _logger.LogError(StructuredLog.Message("Failed").AddException(e));
            
            return new GetBonusPageLinkResultApi
            {
                IsSuccess = false,
                ErrorMessage = e.Message
            };
        }
    }
}