using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.BonusServices.BonusService.Model.Configuration;
using IVS.FuturesTradingServices.Enums;
using IVS.Logging;
using EBonusEventType = IVS.BonusServices.BonusService.Client.Enums.EBonusEventType;
using EBonusType = IVS.BonusServices.BonusService.Client.Enums.EBonusType;

namespace IVS.BonusServices.BonusService.Services;

public interface IInitialDepositBonusAllocationProcessor
{
    Task<CreateBonusAllocationResult> TryAllocateInitialDepositBonusAsync(CreateDepositBasedAllocationRequest request, CancellationToken token);
}

public class InitialDepositBonusAllocationProcessor(
    IBonusConfigurationService bonusConfigurationService,
    IBonusAllocationHedge bonusAllocationHedge,
    ILogger<InitialDepositBonusAllocationProcessor> logger)
    : IInitialDepositBonusAllocationProcessor
{
    public async Task<CreateBonusAllocationResult> TryAllocateInitialDepositBonusAsync(CreateDepositBasedAllocationRequest request, CancellationToken token)
    {
        if (request.BonusConfigurationId != null)
        {
            var getFilteredResult = await bonusConfigurationService.GetFilteredAsync(
                new GetBonusConfigurationsFilteredRequest
                {
                    BonusConfigurationId = request.BonusConfigurationId.Value,
                }, token);
            
            if (getFilteredResult.Count == 0)
            {
                return new CreateBonusAllocationResult
                {
                    IsSuccess = false,
                    ErrorMessage = $"Couldn't find bonus configuration id - {request.BonusConfigurationId}",
                    ErrorType = EGeneralErrorType.ValidationError
                };
            }
            
            var bonusConfiguration = getFilteredResult.First();
            
            return new CreateBonusAllocationResult
            {
                IsSuccess = true, 
                SelectedBonusConfiguration = bonusConfiguration,
                EligibleBonusType = []
            };
        }
        
        // Initial deposit bonus
        var eligibleConfigs = await bonusConfigurationService.GetEligibleAsync(
            request.PreFirstDeposit,
            request.ProductType,
            request.RegulationType, token);
        
        var selectedBonusConfiguration = SelectBestApplicableBonus(request, eligibleConfigs);
        if (selectedBonusConfiguration == null)
        {
            return new CreateBonusAllocationResult
            {
                IsSuccess = false,
                ErrorMessage = "No eligible bonus found.",
                ErrorType = EGeneralErrorType.ValidationError
            };
        }

        if (!bonusAllocationHedge.CanAllocateBonus(selectedBonusConfiguration.BonusType,
                selectedBonusConfiguration.BonusConfigurationId, selectedBonusConfiguration.BonusAmountInUsd))
        {
            logger.LogWarning(StructuredLog.Message("Couldn't allocate bonus - hedge")
                .AddUserRoleId(request.UserRoleId)
                .AddLogPart(StructuredLogKey.ID, selectedBonusConfiguration.BonusConfigurationId));
            return new CreateBonusAllocationResult
            {
                IsSuccess = false,
                ErrorMessage = "Couldn't allocate bonus - hedge",
                ErrorType = EGeneralErrorType.ValidationError
            };
        }
        
        //TODO: remove only if first deposit
        var eligibleBonusTypes = eligibleConfigs
            .Where(bonusConfiguration => bonusConfiguration.EventType != EBonusEventType.InitialDeposit)
            .Select(config => config.BonusType)
            .Distinct()
            .ToList();

        return new CreateBonusAllocationResult
        {
            IsSuccess = true, 
            SelectedBonusConfiguration = selectedBonusConfiguration,
            EligibleBonusType = eligibleBonusTypes
        };
    }
    
    private BonusConfiguration? SelectBestApplicableBonus(CreateBonusAllocationRequest createBonusAllocationRequest, IList<BonusConfiguration> eligibleConfigs)
    {
        if (createBonusAllocationRequest is CreateDepositBasedAllocationRequest createDepositBasedAllocationRequest)
        {
            return eligibleConfigs
                .OrderByDescending(bonusConfiguration => bonusConfiguration.MinDepositAmountInUsd)
                .FirstOrDefault(bonusConfiguration => bonusConfiguration.MinDepositAmountInUsd <=
                                                      createDepositBasedAllocationRequest.DepositAmountInUserCurrency);
        }

        return eligibleConfigs.MaxBy(bonusConfiguration => bonusConfiguration.BonusAmountInUsd);
    }
}