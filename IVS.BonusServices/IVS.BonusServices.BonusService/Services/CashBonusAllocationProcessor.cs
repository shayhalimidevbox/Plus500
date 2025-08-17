using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.BonusServices.BonusService.Model.Configuration;
using IVS.BonusServices.BonusService.Repositories;
using IVS.Enums;
using IVS.FuturesTradingServices.Enums;
using IVS.Logging;
using IVS.Web.CashierService.Client;

namespace IVS.BonusServices.BonusService.Services;

public interface ICashBonusAllocationProcessor
{
    Task<CreateBonusAllocationResult> TryAllocateCashBonusAsync(CreateCashBonusAllocationRequest request, CancellationToken token);
}

public class CashBonusAllocationProcessor(
    IBonusConfigurationService bonusConfigurationService,
    IBonusAllocationRepository allocationRepository,
    ICashierServiceClient cashierServiceClient,
    ILogger<CashBonusAllocationProcessor> logger) : 
    ICashBonusAllocationProcessor
{
    public async Task<CreateBonusAllocationResult> TryAllocateCashBonusAsync(CreateCashBonusAllocationRequest request, CancellationToken token)
    {
        var getFilteredResponse = await cashierServiceClient.UserEvents
            .GetFilteredAsync((int)request.UserRoleId, [EUserProductEventType.FirstDeposit], token);
        
        if (!getFilteredResponse.IsSuccess)
        {
            var message = $"Cash bonus not allocated - UserEvents.GetFilteredAsync failed. Error: {getFilteredResponse.ErrorMessage}";
            logger.LogWarning(StructuredLog.Message(message)
                .AddUserRoleId(request.UserRoleId)
                .AddLogPart(StructuredLogKey.ID, request.BonusConfigurationId));
            return new CreateBonusAllocationResult
            {
                IsSuccess = false,
                ErrorMessage = message,
                ErrorType = EGeneralErrorType.UnexpectedError
            }; 
        }
        
        if (getFilteredResponse.Data.Count == 0)
        {
            const string message = "Cash bonus not allocated - User is not a depositor";
            logger.LogWarning(StructuredLog.Message(message)
                .AddUserRoleId(request.UserRoleId)
                .AddLogPart(StructuredLogKey.ID, request.BonusConfigurationId));
            return new CreateBonusAllocationResult
            {
                IsSuccess = false,
                ErrorMessage = message,
                ErrorType = EGeneralErrorType.ValidationError
            };
        }
        
        if (request.AdminPermissionLevel != EAdminPermissionLevel.BonusConfigurationAdmin && 
            request.AdminPermissionLevel != EAdminPermissionLevel.System)
        {
            const string message = "Permission level not sufficient to allocate a cash bonus.";
            logger.LogWarning(StructuredLog.Message(message)
                .AddUserRoleId(request.UserRoleId)
                .AddLogPart(StructuredLogKey.ID, request.BonusConfigurationId));
            return new CreateBonusAllocationResult
            {
                IsSuccess = false,
                ErrorMessage = message,
                ErrorType = EGeneralErrorType.ValidationError
            };
        }
        
        var bonusConfigurationList = await bonusConfigurationService.GetFilteredAsync(new GetBonusConfigurationsFilteredRequest
        {
            BonusConfigurationId = request.BonusConfigurationId
        }, token);
        if (bonusConfigurationList.Count != 1)
        {
            const string message = "Bonus configuration not found or found more than one bonus configuration with the same id.";
            logger.LogWarning(StructuredLog.Message(message)
                .AddUserRoleId(request.UserRoleId)
                .AddLogPart(StructuredLogKey.ID, request.BonusConfigurationId));
            return new CreateBonusAllocationResult
            {
                IsSuccess = false,
                ErrorMessage = message,
                ErrorType = EGeneralErrorType.ValidationError
            };
        }

        var bonusConfiguration = bonusConfigurationList.First();
        
        var result = await CanAllocateAsync(bonusConfiguration, request.UserRoleId, token);
        if (!result.IsSuccess)
        {
            var message = "Cannot allocate bonus - validation failed. " + result.ErrorMessage;
            logger.LogWarning(StructuredLog.Message(message)
                .AddUserRoleId(request.UserRoleId)
                .AddLogPart(StructuredLogKey.ID, request.BonusConfigurationId));
            return new CreateBonusAllocationResult
            {
                IsSuccess = false,
                ErrorMessage = message,
                ErrorType = result.ErrorType
            };
        }
        
        return new CreateBonusAllocationResult
        {
            IsSuccess = true,
            SelectedBonusConfiguration = bonusConfiguration
        };
    }

    private async Task<CanAllocateCashBonusResult> CanAllocateAsync(BonusConfiguration bonusConfiguration, long userRoleId, CancellationToken token)
    {
        var getBonusAllocationsFilteredRequest = new GetBonusAllocationsFilteredRequest
        {
            UserRoleId = userRoleId,
            BonusConfigurationId = bonusConfiguration.BonusConfigurationId
        };
        var getBonusAllocationsFilteredResult = await allocationRepository.GetFilteredAsync(getBonusAllocationsFilteredRequest, token);
        
        if (getBonusAllocationsFilteredResult.Records != null && 
            getBonusAllocationsFilteredResult.Records?.Count >= bonusConfiguration.MaxBonusCountPerUser)
        {
            return new CanAllocateCashBonusResult
            {
                IsSuccess = false,
                ErrorMessage = "User has reached the maximum number of bonuses from this configuration!",
                ErrorType = EGeneralErrorType.ValidationError
            };
        }
        
        return new CanAllocateCashBonusResult
        {
            IsSuccess = true
        };
    }
}

public class CanAllocateCashBonusResult
{
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
    public EGeneralErrorType? ErrorType { get; set; }
}