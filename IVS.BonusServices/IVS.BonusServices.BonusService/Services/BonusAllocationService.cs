using AutoMapper;
using IVS.BonusServices.BonusService.Calculations;
using IVS.BonusServices.BonusService.Client.ClientApi.Allocation;
using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Extensions;
using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.BonusServices.BonusService.Model.Configuration;
using IVS.BonusServices.BonusService.Repositories;
using IVS.Enums;
using IVS.FuturesTradingServices.Enums;
using IVS.FuturesTradingServices.FuturesTradingService.Client;
using IVS.FuturesTradingServices.FuturesTradingService.Client.Api.BackOffice.Commissions;
using IVS.Logging;
using Microsoft.EntityFrameworkCore;
using EBonusType = IVS.BonusServices.BonusService.Client.Enums.EBonusType;

namespace IVS.BonusServices.BonusService.Services;

public interface IBonusAllocationService
{
    Task<GetBonusAllocationsFilteredResult> GetFilteredAsync(GetBonusAllocationsFilteredRequest request,
        CancellationToken token);
    Task<GetBonusAllocationsFilteredResult> GetBonusSnapshotAsync(GetBonusAllocationSnapshotRequest request, CancellationToken token);
    Task<BonusAllocationUpdateResult> UpdateAsync(BonusAllocation cachedAllocation, List<BonusAllocationUpdateRequest> updateRequests, bool completeUpdate, CancellationToken token);
    Task<CreateBonusAllocationResult> TryAllocateAsync(CreateBonusAllocationRequest createBonusAllocationRequest, CancellationToken token);
    Task<List<BonusAllocationLogBundle>> GetFilteredLogsAsync(GetBonusAllocationsLogRequest request, CancellationToken token);
    Task<decimal> GetTotalAmountInUserCurrencyByFilterAsync(GetAllocationsTotalAmountByFilterRequest request, CancellationToken token);
    Task<GetAllocationsLogReportByFilterResult> GetAllocationsLogReportByFilterAsync(GetAllocationsLogReportByFilterRequest request, CancellationToken token);
}

public class BonusAllocationService : IBonusAllocationService
{
    private readonly IBonusAllocationRepository _allocationRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<BonusAllocationService> _logger;
    private readonly IEventsPublisher _eventsPublisher;
    private readonly INotificationProcessor _notificationProcessor;
    private readonly IOngoingBonusAllocationProcessor _ongoingBonusAllocationProcessor;
    private readonly ICashBonusAllocationProcessor _cashBonusAllocationProcessor;
    private readonly IInitialDepositBonusAllocationProcessor _initialDepositBonusAllocationProcessor;
    private readonly IFuturesTradingServiceClient _futuresTradingServiceClient;
    private readonly IBonusConfigurationService _bonusConfigurationService;

    private const int MAX_BONUS_ALLOCATION = 10;
    
    public BonusAllocationService(
        IBonusAllocationRepository allocationRepository,
        IMapper mapper,
        ILogger<BonusAllocationService> logger,
        IEventsPublisher eventsPublisher,
        INotificationProcessor notificationProcessor,
        IOngoingBonusAllocationProcessor ongoingBonusAllocationProcessor,
        ICashBonusAllocationProcessor cashBonusAllocationProcessor,
        IInitialDepositBonusAllocationProcessor initialDepositBonusAllocationProcessor, 
        IFuturesTradingServiceClient futuresTradingServiceClient, 
        IBonusConfigurationService bonusConfigurationService)
    {
        _allocationRepository = allocationRepository;
        _mapper = mapper;
        _logger = logger;
        _eventsPublisher = eventsPublisher;
        _notificationProcessor = notificationProcessor;
        _ongoingBonusAllocationProcessor = ongoingBonusAllocationProcessor;
        _cashBonusAllocationProcessor = cashBonusAllocationProcessor;
        _initialDepositBonusAllocationProcessor = initialDepositBonusAllocationProcessor;
        _futuresTradingServiceClient = futuresTradingServiceClient;
        _bonusConfigurationService = bonusConfigurationService;
    }
    
    public async Task<GetBonusAllocationsFilteredResult> GetFilteredAsync(GetBonusAllocationsFilteredRequest request, CancellationToken token)
    {
        try
        {
           return await _allocationRepository.GetFilteredAsync(request, token);
        }
        catch (Exception e)
        {
            return new GetBonusAllocationsFilteredResult
            {
                IsSuccess = false,
                ErrorType = EGeneralErrorType.UnexpectedError,
                ErrorMessage = e.Message
            };
        }
    }

    public async Task<GetBonusAllocationsFilteredResult> GetBonusSnapshotAsync(GetBonusAllocationSnapshotRequest request, CancellationToken token)
    {
        try 
        {
            var allocations = await _allocationRepository.GetSnapshotRecordsAsync(request, token); 
            var allocationsIds = allocations.Records?
                .Select(row => row.BonusAllocation.BonusAllocationId)
                .ToArray();
            
            var snapshotRequest = new GetBonusAllocationsAmountsSnapshotRequest
            {
                SnapshotDate = request.SnapshotDate,
                BonusAllocationsIds = allocationsIds!
            };
            
            var remainingAmountsSnapshot = await _allocationRepository.GetAllocationsAmountsSnapshotAsync(snapshotRequest, token);
            var recordsForSnapshot = new List<BonusAllocationBundle>();
            
            foreach (var allocation in allocations.Records!)
            {
                if (remainingAmountsSnapshot.TryGetValue(allocation.BonusAllocation.BonusAllocationId, out var remainingAmountSnapshot))
                {
                    allocation.BonusAllocation.RemainingAmountInUserCurrency = remainingAmountSnapshot.RemainingAmountInUserCurrency;
                    allocation.BonusAllocation.Status = remainingAmountSnapshot.Status;
                    allocation.BonusAllocation.LastUpdateDate = remainingAmountSnapshot.LastModificationDate;
                    recordsForSnapshot.Add(allocation);
                }
                
                else if (allocation.BonusAllocation.Status is EBonusAllocationStatus.PartiallyUsed or EBonusAllocationStatus.Allocated 
                         && allocation.BonusAllocation.LastUpdateDate < request.SnapshotDate)
                {
                    recordsForSnapshot.Add(allocation);

                }
            }
            allocations.Records = recordsForSnapshot;
            return allocations;
        }
        
        catch (Exception e)
        {
            return new GetBonusAllocationsFilteredResult
            {
                IsSuccess = false,
                ErrorType = EGeneralErrorType.UnexpectedError,
                ErrorMessage = e.Message
            };
        }

    }

    public async Task<List<BonusAllocationLogBundle>> GetFilteredLogsAsync(GetBonusAllocationsLogRequest request, CancellationToken token)
    {
        return await _allocationRepository.GetFilteredLogsAsync(request, token);
    }

    public Task<decimal> GetTotalAmountInUserCurrencyByFilterAsync(GetAllocationsTotalAmountByFilterRequest request, CancellationToken token)
    {
        return _allocationRepository.GetTotalAmountInUserCurrencyByFilterAsync(request, token);
    }

    public async Task<GetAllocationsLogReportByFilterResult> GetAllocationsLogReportByFilterAsync(GetAllocationsLogReportByFilterRequest request, CancellationToken token)
    {
        try
        {
            var getAllocationsLogReportByFilterResult = await _allocationRepository.GetAllocationsLogReportByFilterAsync(request, token);
            var records = getAllocationsLogReportByFilterResult.Records;
            var commissionIdToLog = records!
                .Where(record => record.TriggerId != null)
                .ToDictionary(x => (long)x.TriggerId!, y => y);
            var commissionsReportByFilterResult = await _futuresTradingServiceClient.BackOffice.GetCommissionsByIdsAsync(
                new GetCommissionsByIdsRequestApi 
                {
                    CommissionsIds = commissionIdToLog.Keys.ToList() 
                }, token);
            if (!commissionsReportByFilterResult.IsSuccess)
            {
                return new GetAllocationsLogReportByFilterResult
                {
                    IsSuccess = false,
                    ErrorMessage = "GetCommissionsByIdsAsync failed: " + commissionsReportByFilterResult.ErrorMessage
                };
            }

            var commissions = commissionsReportByFilterResult.Commissions;
            foreach (var commission in commissions)
            {
                commissionIdToLog[commission.CommissionId].TradeId = commission.TradeId;
                commissionIdToLog[commission.CommissionId].CommissionType = commission.Type;
            }

            return getAllocationsLogReportByFilterResult;
        }
        catch (Exception e)
        {
            return new GetAllocationsLogReportByFilterResult
            {
                IsSuccess = false,
                ErrorMessage = e.Message
            };
        }
    }

    public async Task<BonusAllocationUpdateResult> UpdateAsync(BonusAllocation cachedAllocation, List<BonusAllocationUpdateRequest> updateRequests, bool completeUpdate, CancellationToken token)
    {
        var lastCacheAllocation = cachedAllocation;
        foreach (var bonusUpdateRequest in updateRequests)
        {
            await _allocationRepository.UpdateByCachedCopyAsync(lastCacheAllocation, bonusUpdateRequest.ModifiedAllocation, bonusUpdateRequest.TriggerId, token);
            lastCacheAllocation = bonusUpdateRequest.ModifiedAllocation;
        }

        if (!completeUpdate) return new BonusAllocationUpdateResult();
        try
        {
            await _allocationRepository.CompleteAsync(token);
            return new BonusAllocationUpdateResult
            {
                IsSuccess = true
            };
        }
        catch (DbUpdateConcurrencyException e)
        {
            _allocationRepository.Clear();
            _logger.LogWarning(StructuredLog
                .RateLimit($"failed to update {cachedAllocation.BonusAllocationId}", 1, TimeSpan.FromMinutes(10))
                .AddException(e)
                .AddUserRoleId(cachedAllocation.UserRoleId)
                .AddLogPart(StructuredLogKey.ID, cachedAllocation.BonusAllocationId));
            return new BonusAllocationUpdateResult()
            {
                IsSuccess = false,
                ErrorType = EBonusAllocationUpdateErrorType.ConcurrencyError
            };
        }
    }

    public async Task<CreateBonusAllocationResult> TryAllocateAsync(CreateBonusAllocationRequest createBonusAllocationRequest, CancellationToken cancellationToken)
    {
        try
        {
            var utcNow = DateTime.UtcNow;
            CreateBonusAllocationResult result;
            if (createBonusAllocationRequest is CreateOngoingBonusAllocationRequest createOngoingBonusAllocationRequest)
            {
                result = await _ongoingBonusAllocationProcessor.TryAllocateOngoingBonusAsync(createOngoingBonusAllocationRequest, cancellationToken);
            }
            else if (createBonusAllocationRequest is CreateDepositBasedAllocationRequest createDepositBasedAllocationRequest)
            {
                result = await _initialDepositBonusAllocationProcessor.TryAllocateInitialDepositBonusAsync(createDepositBasedAllocationRequest, cancellationToken);
            }
            else if (createBonusAllocationRequest is CreateCashBonusAllocationRequest createCashBonusAllocationRequest)
            {
                result = await _cashBonusAllocationProcessor.TryAllocateCashBonusAsync(createCashBonusAllocationRequest, cancellationToken);
            }
            else
            {
                return new CreateBonusAllocationResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Invalid bonus allocation request",
                    ErrorType = EGeneralErrorType.ValidationError
                };
            }

            if (!result.IsSuccess)
            {
                return result;
            }

            var selectedBonusConfiguration = result.SelectedBonusConfiguration!;
            var bonusType = selectedBonusConfiguration.BonusType;
            var eventType = selectedBonusConfiguration.EventType;
            
            var generalValidationResult = GeneralValidator(selectedBonusConfiguration);
            if (!generalValidationResult.IsSuccess)
            {
                return generalValidationResult;
            }
            var getFilteredResult = await _allocationRepository.GetFilteredAsync(new GetBonusAllocationsFilteredRequest()
            {
                UserRoleId = createBonusAllocationRequest.UserRoleId,
                BonusTypes = [bonusType],
                Status = EBonusAllocationStatusExtensions.Active
            }, cancellationToken);
            var activeBonusTypeAllocations = (getFilteredResult.Records ?? [])
                .Select(allocation => allocation.BonusAllocation)
                .ToList();

            // Do we want to limit the user if it can allocate the original bonus but not the code bonus additionally?
            // 1. Let them 2. Fail them 3. Fail only bonus code (not probable)
            if (activeBonusTypeAllocations.Count >= MAX_BONUS_ALLOCATION)
            {
                var message = $"There are already {MAX_BONUS_ALLOCATION} active bonuses for user role {createBonusAllocationRequest.UserRoleId}";
                _logger.Error(StructuredLog.Message(message));
                
                return new CreateBonusAllocationResult
                {
                    IsSuccess = false,
                    ErrorType = EGeneralErrorType.ValidationError,
                    ErrorMessage = message
                };
            }

            await CreateAllocation(selectedBonusConfiguration);
            if (result.EligibleBonusType != null)
            {
                await _eventsPublisher.PublishEligibleBonusAsync(createBonusAllocationRequest.UserRoleId, result.EligibleBonusType!, cancellationToken);
            }

            // We are not allocating a bonus code, only the requested by id bonus configuration 
            if (createBonusAllocationRequest is CreateDepositBasedAllocationRequest { BonusConfigurationId: not null })
            {
                return new CreateBonusAllocationResult
                {
                    IsSuccess = true
                };
            }
            
            // After validations for the original bonus, we can attach a bonus code safely
            if (createBonusAllocationRequest.BonusCode != null)
            {
                var getConfigurationsFilteredResult = await _bonusConfigurationService.GetFilteredAsync(new GetBonusConfigurationsFilteredRequest
                {
                    BonusCode = createBonusAllocationRequest.BonusCode,
                    EventType = [eventType],
                }, cancellationToken);
                var bonusCodeConfiguration = getConfigurationsFilteredResult.FirstOrDefault();
                if (bonusCodeConfiguration != null)
                {
                    // TODO Extra validations?
                    // Max amound of uses for the same bonus code - not relevant for initial deposit
                    await CreateAllocation(bonusCodeConfiguration);
                }
            }

            return new CreateBonusAllocationResult
            {
                IsSuccess = true
            };

            async Task CreateAllocation(BonusConfiguration bonusConfiguration)
            {
                var bonusAllocation = await CreateBonusAllocationAsync(createBonusAllocationRequest, bonusConfiguration, utcNow, cancellationToken);
                activeBonusTypeAllocations.Add(bonusAllocation);
                var bonusTypeSummary = new BonusTypeSummary()
                {
                    ActiveBonusAmount = activeBonusTypeAllocations.ToActiveBonusAmount(),
                    BonusType = bonusType,
                    LastUpdateDate = bonusAllocation.LastUpdateDate
                };
                await _eventsPublisher.PublishAllocationSummaryAsync(createBonusAllocationRequest.UserRoleId, bonusTypeSummary, cancellationToken);
                
                await _eventsPublisher.PublishBonusAllocationChange(bonusAllocation, bonusType, EProductType.Futures, cancellationToken);
            
                await _notificationProcessor.SendBonusAllocationNotificationAsync(bonusAllocation, bonusType, eventType, cancellationToken);
            }
        }
        catch (Exception e)
        {
            var message = $"Error while trying to allocate bonus for user role {createBonusAllocationRequest.UserRoleId}. Exception: {e.Message}";
            _logger.Error(StructuredLog.Message(message).AddException(e));
                
            return new CreateBonusAllocationResult
            {
                IsSuccess = false,
                ErrorType = EGeneralErrorType.UnexpectedError,
                ErrorMessage = message
            };
        }
    }

    private CreateBonusAllocationResult GeneralValidator(BonusConfiguration bonusConfiguration)
    {
        if (bonusConfiguration is
            {
                BonusType: EBonusType.CommissionCredit, 
                TimeToLiveDays: null
            })
        {
            return new CreateBonusAllocationResult
            {
                IsSuccess = false,
                ErrorMessage = "TimeToLiveDays must not be null!",
                ErrorType = EGeneralErrorType.ValidationError
            };
        }
        
        return new CreateBonusAllocationResult
        {
            IsSuccess = true
        };
    }

    private async Task<BonusAllocation> CreateBonusAllocationAsync(
        CreateBonusAllocationRequest createBonusAllocationRequest, BonusConfiguration selectedBonusConfiguration,
        DateTime utcNow, CancellationToken cancellationToken)
    {
        var bonusAllocation = _mapper.Map<BonusAllocation>(createBonusAllocationRequest);
        
        bonusAllocation.AssignedByAdminId = createBonusAllocationRequest switch
        {
            CreateOngoingBonusAllocationRequest createOngoingBonusAllocationRequest =>
                createOngoingBonusAllocationRequest.AssignedByAdminId,
            CreateCashBonusAllocationRequest createCashBonusAllocationRequest => 
                createCashBonusAllocationRequest.AssignedByAdminId,
            _ => null
        };
        
        var bonusType = selectedBonusConfiguration.BonusType;
        var allocationAmount = CalculationUtils.ConvertCurrency(selectedBonusConfiguration.BonusAmountInUsd, "USD", "USD");
        var remainingAmount = bonusType == EBonusType.Cash ? 0m : allocationAmount;
        var status = bonusType == EBonusType.Cash ? EBonusAllocationStatus.Fulfilled : EBonusAllocationStatus.Allocated;

        bonusAllocation.BonusAmountInUserCurrency = allocationAmount;
        bonusAllocation.RemainingAmountInUserCurrency = remainingAmount;
        bonusAllocation.Status = status;
        bonusAllocation.BonusConfigurationId = selectedBonusConfiguration.BonusConfigurationId;
        bonusAllocation.Revision = selectedBonusConfiguration.Revision;
        bonusAllocation.LastUpdateDate = bonusAllocation.CreationDate = utcNow;
        bonusAllocation.UserRoleId = createBonusAllocationRequest.UserRoleId;
        
        if (selectedBonusConfiguration.TimeToLiveDays != null)
        {
            bonusAllocation.ExpiryDate = DateTime.UtcNow.AddDays(selectedBonusConfiguration.TimeToLiveDays.Value);
        }

        var bonusAllocationId = await _allocationRepository.InsertAsync(bonusAllocation, cancellationToken);
        bonusAllocation.BonusAllocationId = bonusAllocationId;
        
        return bonusAllocation;
    }
}