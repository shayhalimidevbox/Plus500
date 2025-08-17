using AutoMapper;
using IVS.BonusServices.BonusService.Client.ClientApi.CfdBonuses;
using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Common;
using IVS.BonusServices.BonusService.Model.CfdBonuses;
using IVS.BonusServices.IvsMediator.Client.ClientApi;
using IVS.BonusServices.IvsMediator.Client.ClientApi.RetentionBonusApi;
using IVS.Enums;
using IVS.Logging;

namespace IVS.BonusServices.BonusService.Services;

public interface ICfdBonusInfoService
{
    Task<BonusInfoApi> GetCfdBonusInfoByCountryCodeAsync(int bonusId, string countryCode, CancellationToken token);
    Task<List<BonusTableRecordApi>> GetCfdBonusTableByCountryAndOperatorAsync(string countryCode,
        EOperatorType operatorType, CancellationToken token);
    Task<string> GetCfdBonusPageLinkByCountryAndLanguageAsync(string countryCode, string twoLetterLanguageCode, CancellationToken token);
    Task<List<BonusGrantCustomers>> GrantCfdBonusToCustomersAsync(EBonusEventType bonusEventType, int? bonusId, List<int> customersIds, CancellationToken token);
    Task<GetEligibleForBonusResult> GetCfdBonusEligibilityAsync(GetEligibleForBonusRequest request, CancellationToken token);
}

public class CfdBonusInfoService : ICfdBonusInfoService
{
    private readonly ILogger<CfdBonusInfoService> _logger;
    private readonly IIvsMediatorServiceClient _mediatorClient;
    private readonly IMapper _mapper;

    public CfdBonusInfoService(IIvsMediatorServiceClient mediatorClient, IMapper mapper, ILogger<CfdBonusInfoService> logger)
    {
        _mediatorClient = mediatorClient;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<BonusInfoApi> GetCfdBonusInfoByCountryCodeAsync(int bonusId, string countryCode, CancellationToken token)
    {
        var bllCacheResult = await _mediatorClient.CfdBonuses.GetBonusInfoByCountryAsync(bonusId, countryCode, token);
        
        if (!bllCacheResult.IsSuccess)
        {
            throw new Exception($"Failed to get bonus info for bonusId '{bonusId}': {bllCacheResult.ErrorMessage}");
        }
        
        return _mapper.Map<BonusInfoApi>(bllCacheResult.Output);
    }
    
    public async Task<List<BonusTableRecordApi>> GetCfdBonusTableByCountryAndOperatorAsync(string countryCode, EOperatorType operatorType, CancellationToken token)
    {
        var bllCacheResult = await _mediatorClient.CfdBonuses.GetBonusTableByCountryAndOperatorAsync(countryCode, operatorType, token);
        
        if (!bllCacheResult.IsSuccess)
        {
            throw new Exception($"Failed to get bonus table by countryCode '{countryCode}' & operatorType '{operatorType}' : {bllCacheResult.ErrorMessage}");
        }

        return bllCacheResult.Output.Select(b => _mapper.Map<BonusTableRecordApi>(b)).ToList();
    }
    
    public async Task<string> GetCfdBonusPageLinkByCountryAndLanguageAsync(string countryCode, string twoLetterLanguageCode, CancellationToken token)
    {
        var bllCacheResult = await _mediatorClient.CfdBonuses.GetBonusPageLinkByCountryAndLanguageAsync(countryCode, twoLetterLanguageCode, token);
        
        if (!bllCacheResult.IsSuccess)
        {
            throw new Exception($"Failed to get bonus page link by countryCode '{countryCode}' & languageCode '{twoLetterLanguageCode}': {bllCacheResult.ErrorMessage}");
        }

        return bllCacheResult.Output;
    }

    public async Task<List<BonusGrantCustomers>> GrantCfdBonusToCustomersAsync(EBonusEventType bonusEventType, int? bonusId, List<int> customersIds, CancellationToken token)
    {
        return bonusEventType switch
        {
            EBonusEventType.OngoingDeposit when bonusId.HasValue => 
                await GrantOnGoingDepositBonusToCustomersAsync(bonusId.Value, customersIds, token),
            
            EBonusEventType.AutomaticRetention => 
                await GrantAutomaticRetentionBonusToCustomersAsync(customersIds, token),
            
            _ => throw new Exception($"Invalid bonus event type - '{bonusEventType}'")
        };
    }

    private async Task<List<BonusGrantCustomers>> GrantOnGoingDepositBonusToCustomersAsync(int bonusId, List<int> customerIds, CancellationToken token)
    {
        var result = await _mediatorClient.CfdBonuses.GrantOnGoingDepositBonusToCustomersAsync(bonusId, customerIds, token);

        if (!result.IsSuccess || !result.Output.Any())
        {
            throw new Exception($"Failed to grant bonusID '{bonusId}' for '{customerIds.Count}' users with error '{result.ErrorMessage}'. CustomerIds: '{string.Join(", ", customerIds)}'");
        }

        foreach (var grantedInfoApi in result.Output)
        {
            _logger.LogInformation(new StructuredLog("OnGoingDeposit Bonus request finished")
                .AddUserId(grantedInfoApi.UserId)
                .AddCustomerId(grantedInfoApi.CustomerId)
                .AddBonusId(grantedInfoApi.GivenBonusId)
                .AddBonusRequestStatus(grantedInfoApi.Status.ToString()));
        }

        var customersWhoGrantedBonus =  result.Output
            .Where(r => r.Status == EUserBonusStatus.Success)
            .Select(r => new BonusGrantCustomers
            {
                CustomerId = r.CustomerId,
                BonusId = r.GivenBonusId,
                BonusEventType = EBonusEventType.OngoingDeposit
            })
            .ToList();

        return customersWhoGrantedBonus;
    }
    
    private async Task<List<BonusGrantCustomers>> GrantAutomaticRetentionBonusToCustomersAsync(List<int> customersIds, CancellationToken token)
    {
        var result = await _mediatorClient.CfdBonuses.GrantAutomaticRetentionBonusToCustomersAsync(customersIds, token);

        if (!result.IsSuccess || !result.Output.Any())
        {
            throw new Exception($"Failed to grant AutomaticRetention bonus to {customersIds.Count} users: {result.ErrorMessage}");
        }
        
        foreach (var grantedInfoApi in result.Output)
        {
            _logger.LogInformation(new StructuredLog("AutomaticRetention Bonus request finished")
                .AddUserId(grantedInfoApi.UserId)
                .AddCustomerId(grantedInfoApi.CustomerId)
                .AddBonusId(grantedInfoApi.GivenBonusId)
                .AddBonusRequestStatus(grantedInfoApi.Status.ToString()));
        }

        var customersWhoGrantedBonus = result.Output
            .Where(r => r.Status == EUserBonusStatus.Success)
            .Select(r => new BonusGrantCustomers
            {
                CustomerId = r.CustomerId,
                BonusId = r.GivenBonusId,
                BonusEventType = EBonusEventType.AutomaticRetention
            })
            .ToList();

        return customersWhoGrantedBonus;
    }

    public async Task<GetEligibleForBonusResult> GetCfdBonusEligibilityAsync(GetEligibleForBonusRequest request, CancellationToken token)
    {
        if (request.ProductType != EProductType.CFD)
        {
            return new GetEligibleForBonusResult
            {
                IsSuccess = false,
                ErrorMessage = "Failed to get bonus eligibility: bonus eligibility can only be checked for productType CFD"
            };
        }
        var requestApi = _mapper.Map<EligibleForBonusRequestApi>(request);
        var result = await _mediatorClient.CfdBonuses.GetCfdBonusEligibilityAsync(requestApi, token);
        
        return new GetEligibleForBonusResult
        {
            IsSuccess = result.IsSuccess,
            IsEligibleForBonus = result.IsEligibleForBonus,
            ErrorMessage = result.ErrorMessage
        };
    }
}