using System.Diagnostics;
using AutoMapper;
using IVS.BonusServices.BonusService.Client.ClientApi.Allocation;
using IVS.BonusServices.BonusService.Client.ClientApi.CfdBonuses;
using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Common;
using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.BonusServices.BonusService.Model.CfdBonuses;
using IVS.BonusServices.BonusService.Services;
using IVS.FuturesTradingServices.Enums;
using IVS.Logging;
using Microsoft.AspNetCore.Mvc;
using EBonusEventType = IVS.BonusServices.BonusService.Client.Enums.EBonusEventType;

namespace IVS.BonusServices.BonusService.Controllers;

[ApiController]
[Route("[controller]")]
public class BonusAllocationController : ControllerBase
{
    private readonly IBonusAllocationService _bonusAllocationService;
    private readonly ICfdBonusInfoService _cfdBonusService;
    private readonly ILogger<BonusAllocationController> _logger;
    private readonly IMapper _mapper;
    private readonly IBonusSummaryProcessor _bonusSummaryProcessor;

    public BonusAllocationController(IBonusAllocationService bonusAllocationService, ILogger<BonusAllocationController> logger, IMapper mapper, IBonusSummaryProcessor bonusSummaryProcessor, ICfdBonusInfoService cfdBonusService)
    {
        _bonusAllocationService = bonusAllocationService;
        _cfdBonusService = cfdBonusService;
        _logger = logger;
        _mapper = mapper;
        _bonusSummaryProcessor = bonusSummaryProcessor;
    }

    [HttpPost]
    [Route("GetSummary")]
    public async Task<BonusSummaryResultApi> GetSummaryAsync([FromBody] BonusSummaryRequestApi requestApi,
        CancellationToken token)
    {
        Activity.Current.AddUserRoleId(requestApi.UserRoleId);
        try
        {
            var request = _mapper.Map<BonusSummaryRequest>(requestApi);
            var response = await _bonusSummaryProcessor.GetSummaryAsync(request, token);
            return new BonusSummaryResultApi
            {
                IsSuccess = true,
                Output = _mapper.Map<BonusSummaryResponseApi>(response)
            };
        }
        catch (Exception e)
        {
            Activity.Current.AddExceptionAsError(e);
            _logger.LogError(StructuredLog
                .Message("Failed")
                .AddException(e));
            return new BonusSummaryResultApi()
            {
                IsSuccess = false,
                ErrorMessage = e.Message
            };
        }
    }

    [HttpPost]
    [Route("GetAllocations")]
    public async Task<BonusAllocationResultApi> GetAllocationsAsync([FromBody] BonusAllocationRequestApi requestApi,
        CancellationToken token)
    {
        if (requestApi.UserRoleId != null)
        {
            Activity.Current.AddUserRoleId(requestApi.UserRoleId.Value);
        }
        try
        {
            var request = _mapper.Map<GetBonusAllocationsFilteredRequest>(requestApi);
            var getBonusAllocationsFilteredResult = await _bonusAllocationService.GetFilteredAsync(request, token);
            return _mapper.Map<BonusAllocationResultApi>(getBonusAllocationsFilteredResult);
        }
        catch (Exception e) when (e is TaskCanceledException || e is HttpRequestException)
        {
            return new BonusAllocationResultApi
            {
                IsSuccess = false,
                ErrorMessage = e.Message,
                ErrorType = EGeneralErrorType.ConnectivityError
            };
        }
        catch (Exception e)
        {
            Activity.Current.AddExceptionAsError(e);
            _logger.LogError(StructuredLog
                .Message("Failed")
                .AddException(e));
            return new BonusAllocationResultApi()
            {
                IsSuccess = false,
                ErrorMessage = e.Message,
                ErrorType = EGeneralErrorType.UnexpectedError
            };
        }
    }
    
    [HttpPost]
    [Route("GetAllocationsSnapshot")]
    public async Task<BonusAllocationResultApi> GetAllocationsSnapshotAsync([FromBody] BonusAllocationSnapshotRequestApi requestApi,
        CancellationToken token)
    {
        try
        {
            var request = _mapper.Map<GetBonusAllocationSnapshotRequest>(requestApi);
            var getBonusAllocationsFilteredResult = await _bonusAllocationService.GetBonusSnapshotAsync(request, token);
            return _mapper.Map<BonusAllocationResultApi>(getBonusAllocationsFilteredResult);
        }
        catch (Exception e) when (e is TaskCanceledException || e is HttpRequestException)
        {
            return new BonusAllocationResultApi
            {
                IsSuccess = false,
                ErrorMessage = e.Message,
                ErrorType = EGeneralErrorType.ConnectivityError
            };
        }
        catch (Exception e)
        {
            Activity.Current.AddExceptionAsError(e);
            _logger.LogError(StructuredLog
                .Message("Failed")
                .AddException(e));
            return new BonusAllocationResultApi()
            {
                IsSuccess = false,
                ErrorMessage = e.Message,
                ErrorType = EGeneralErrorType.UnexpectedError
            };
        }
    }
    
    [HttpPost]
    [Route("GetAllocationsTotalAllocatedAmountByFilter")]
    public async Task<GetAllocationsTotalAmountByFilterResultApi> GetAllocationsTotalAllocatedAmountByFilterAsync(GetAllocationsTotalAllocatedAmountByFilterRequestApi requestApi, CancellationToken token)
    {
        Activity.Current.AddUserRoleId(requestApi.UserRoleId);
        try
        {
            var request = _mapper.Map<GetAllocationsTotalAmountByFilterRequest>(requestApi);
            var getBonusAllocationsFilteredResult = await _bonusAllocationService.GetTotalAmountInUserCurrencyByFilterAsync(request, token);
            return new GetAllocationsTotalAmountByFilterResultApi
            {
                IsSuccess = true,
                TotalAmountInUserCurrency = getBonusAllocationsFilteredResult
            };
        }
        catch (Exception e)
        {
            Activity.Current.AddExceptionAsError(e);
            _logger.LogError(StructuredLog
                .Message("Failed")
                .AddException(e));
            return new GetAllocationsTotalAmountByFilterResultApi()
            {
                IsSuccess = false,
                ErrorMessage = e.Message,
            };
        }
    }
    
    [HttpPost]
    [Route("GetAllocationsTotalRemainingAmountByFilter")]
    public async Task<GetAllocationsTotalAmountByFilterResultApi> GetAllocationsTotalRemainingAmountByFilterAsync(GetAllocationsTotalRemainingAmountByFilterRequestApi requestApi, CancellationToken token)
    {
        Activity.Current.AddUserRoleId(requestApi.UserRoleId);
        try
        {
            var request = _mapper.Map<GetAllocationsTotalAmountByFilterRequest>(requestApi);
            request.BonusAllocationStatuses = [EBonusAllocationStatus.Allocated, EBonusAllocationStatus.PartiallyUsed];
            request.GetRemainingAmount = true;
            var getBonusAllocationsFilteredResult = await _bonusAllocationService.GetTotalAmountInUserCurrencyByFilterAsync(request, token);
            return new GetAllocationsTotalAmountByFilterResultApi
            {
                IsSuccess = true,
                TotalAmountInUserCurrency = getBonusAllocationsFilteredResult
            };
        }
        catch (Exception e)
        {
            Activity.Current.AddExceptionAsError(e);
            _logger.LogError(StructuredLog
                .Message("Failed")
                .AddException(e));
            return new GetAllocationsTotalAmountByFilterResultApi()
            {
                IsSuccess = false,
                ErrorMessage = e.Message,
            };
        }
    }

    [HttpPost]
    [Route("GetAllocationsLog")]
    public async Task<GetBonusAllocationsLogResultApi> GetAllocationsLogAsync([FromBody] GetBonusAllocationsLogRequestApi requestApi,
        CancellationToken token)
    {
        Activity.Current.AddUserRoleId(requestApi.UserRoleId);
        try
        {
            var request = _mapper.Map<GetBonusAllocationsLogRequest>(requestApi);
            var bonusAllocationBundles = await _bonusAllocationService.GetFilteredLogsAsync(request, token);
            return new GetBonusAllocationsLogResultApi()
            {
                IsSuccess = true,
                Output = _mapper.Map<List<BonusAllocationLogApi>>(bonusAllocationBundles)
            };
        }
        catch (Exception e)
        {
            Activity.Current.AddExceptionAsError(e);
            _logger.LogError(StructuredLog
                .Message("Failed")
                .AddException(e));
            return new GetBonusAllocationsLogResultApi()
            {
                IsSuccess = false,
                ErrorMessage = e.Message
            };
        }
    }
    
    [HttpPost]
    [Route("GetAllocationsLogReportByFilter")]
    public async Task<GetAllocationsLogReportByFilterResultApi> GetAllocationsLogReportByFilterAsync([FromBody] GetAllocationsLogReportByFilterRequestApi requestApi, CancellationToken token)
    {
        try
        {
            var request = _mapper.Map<GetAllocationsLogReportByFilterRequest>(requestApi);
            var result = await _bonusAllocationService.GetAllocationsLogReportByFilterAsync(request, token);
            return _mapper.Map<GetAllocationsLogReportByFilterResultApi>(result);
        }
        catch (Exception e)
        {
            Activity.Current.AddExceptionAsError(e);
            _logger.LogError(StructuredLog
                .Message("Failed")
                .AddException(e));
            return new GetAllocationsLogReportByFilterResultApi
            {
                IsSuccess = false,
                ErrorMessage = e.Message
            };
        }
    }
    
    [HttpPost]
    [Route("CreateOngoingBonusAllocation")]
    public async Task<CreateBonusAllocationResultApi> CreateOngoingBonusAllocationAsync(
        [FromBody] CreateOngoingBonusAllocationRequestApi requestApi, CancellationToken token)
    {
        Activity.Current.AddUserRoleId(requestApi.UserRoleId);
        try
        {
            var request = _mapper.Map<CreateOngoingBonusAllocationRequest>(requestApi);
            var tryAllocateResult = await _bonusAllocationService.TryAllocateAsync(request, token);
            return _mapper.Map<CreateBonusAllocationResultApi>(tryAllocateResult);
        }
        catch (Exception e)
        {
            Activity.Current.AddExceptionAsError(e);
            _logger.LogError(StructuredLog
                .Message("Failed")
                .AddException(e));
            return new CreateBonusAllocationResultApi
            {
                IsSuccess = false,
                ErrorMessage = e.Message
            };
        }
    }
    
    [HttpPost]
    [Route("CreateInitialDepositBonusAllocation")]
    public async Task<CreateBonusAllocationResultApi> CreateInitialDepositBonusAllocationAsync(
        [FromBody] CreateInitialDepositBonusAllocationRequestApi requestApi, CancellationToken token)
    {
        Activity.Current.AddUserRoleId(requestApi.UserRoleId);
        try
        {
            var request = _mapper.Map<CreateDepositBasedAllocationRequest>(requestApi);
            var tryAllocateResult = await _bonusAllocationService.TryAllocateAsync(request, token);
            return _mapper.Map<CreateBonusAllocationResultApi>(tryAllocateResult);
        }
        catch (Exception e)
        {
            Activity.Current.AddExceptionAsError(e);
            _logger.LogError(StructuredLog
                .Message("Failed")
                .AddException(e));
            return new CreateBonusAllocationResultApi
            {
                IsSuccess = false,
                ErrorMessage = e.Message
            };
        }
    }
    
    [HttpPost]
    [Route("CreateCashBonusAllocation")]
    public async Task<CreateBonusAllocationResultApi> CreateCashBonusAllocationAsync(
        [FromBody] CreateCashBonusAllocationRequestApi requestApi, CancellationToken token)
    {
        Activity.Current.AddUserRoleId(requestApi.UserRoleId);
        try
        {
            var request = _mapper.Map<CreateCashBonusAllocationRequest>(requestApi);
            var tryAllocateResult = await _bonusAllocationService.TryAllocateAsync(request, token);
            return _mapper.Map<CreateBonusAllocationResultApi>(tryAllocateResult);
        }
        catch (Exception e)
        {
            Activity.Current.AddExceptionAsError(e);
            _logger.LogError(StructuredLog
                .Message("Failed")
                .AddException(e));
            return new CreateBonusAllocationResultApi
            {
                IsSuccess = false,
                ErrorMessage = e.Message
            };
        }
    }
    
    [HttpPost]
    [Route("GetCfdBonusEligibility")]
    public async Task<GetCfdEligibleForBonusResultApi> GetCfdBonusEligibilityAsync([FromBody] GetEligibleForBonusRequestApi requestApi, CancellationToken token)
    {
        try
        {
            var request = _mapper.Map<GetEligibleForBonusRequest>(requestApi);
            var response= await _cfdBonusService.GetCfdBonusEligibilityAsync(request, token);
            return _mapper.Map<GetCfdEligibleForBonusResultApi>(response);
        }
        catch (Exception e)
        {
            Activity.Current.AddExceptionAsError(e);
            _logger.LogError(StructuredLog.Message($"Failed to check bonus eligibility for the requested parameters")
                .AddException(e)
                .AddOperatorType(requestApi.OperatorType.ToString())
                .AddCountryCode(requestApi.CountryCode)
                .AddRegulationStatus(requestApi.RegulationStatus)
                .AddIsApprovedProAccount(requestApi.IsApprovedProfessionalAccount));
            
            return new GetCfdEligibleForBonusResultApi
            {
                IsSuccess = false,
                ErrorMessage = e.Message
            };
        }
    }
    
    [HttpPost]
    [Route("GrantCfdBonusToCustomers")]
    public async Task<GrantCfdBonusToCustomerResultApi> GrantCfdBonusToCustomersAsync([FromBody] BonusGrantRequestApi requestApi, CancellationToken token)
    {
        try
        {
            // Run basic input validations
            
            if (!requestApi.CustomersIds.Any())
            {
                return new GrantCfdBonusToCustomerResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = "No customer ids provided"
                };
            }
            
            if (requestApi is { BonusEventType: EBonusEventType.AutomaticRetention, BonusId: not null })
            {
                return new GrantCfdBonusToCustomerResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = "BonusId should be null for AutomaticRetention"
                };
            }
            
            if (requestApi is { BonusEventType: EBonusEventType.OngoingDeposit, BonusId: null })
            {
                return new GrantCfdBonusToCustomerResultApi
                {
                    IsSuccess = false,
                    ErrorMessage = "BonusId should not be null for OngoingDeposit"
                };
            }
            
            var res = await _cfdBonusService.GrantCfdBonusToCustomersAsync(requestApi.BonusEventType, requestApi.BonusId, requestApi.CustomersIds, token);

            return new GrantCfdBonusToCustomerResultApi
            {
                IsSuccess = true,
                Output = new GrantCfdBonusToCustomerApi { CustomersWhoGrantedBonus = res }
            };
        }
        catch (Exception e)
        {
            Activity.Current.AddExceptionAsError(e);
            _logger.LogError(StructuredLog.Message("Failed").AddException(e));
            
            return new GrantCfdBonusToCustomerResultApi
            {
                IsSuccess = false,
                ErrorMessage = e.Message
            };
        }
    }
}