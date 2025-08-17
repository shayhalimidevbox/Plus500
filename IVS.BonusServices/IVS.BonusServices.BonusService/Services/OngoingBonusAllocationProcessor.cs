using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.BonusServices.BonusService.Model.Configuration;
using IVS.FuturesTradingServices.Enums;
using IVS.Logging;

namespace IVS.BonusServices.BonusService.Services;

public interface IOngoingBonusAllocationProcessor
{
    Task<CreateBonusAllocationResult> TryAllocateOngoingBonusAsync(CreateOngoingBonusAllocationRequest request, CancellationToken token);
}

public class OngoingBonusAllocationProcessor(
    IBonusConfigurationService bonusConfigurationService, 
    IOngoingBonusAllocationValidator ongoingBonusAllocationValidator,
    ILogger<OngoingBonusAllocationProcessor> logger)
    : IOngoingBonusAllocationProcessor
{
    public async Task<CreateBonusAllocationResult> TryAllocateOngoingBonusAsync(CreateOngoingBonusAllocationRequest request, CancellationToken token)
    {
        var bonusConfigurationList = await bonusConfigurationService.GetFilteredAsync(new GetBonusConfigurationsFilteredRequest
        {
            BonusConfigurationId = request.BonusConfigurationId
        }, token);
        if (bonusConfigurationList.Count != 1)
        {
            var message = "Bonus configuration not found or found more than one bonus configuration with the same id.";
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
        var maxAllowedPercentage = request.AdminPermissionLevel switch
        {
            EAdminPermissionLevel.BonusSupport => bonusConfiguration.SupportAgentMaxPercentage,
            EAdminPermissionLevel.BonusManagers => bonusConfiguration.SupportManagerMaxPercentage,
            EAdminPermissionLevel.BonusConfigurationAdmin => null,
            EAdminPermissionLevel.System => null,
            _ => throw new ArgumentOutOfRangeException(
                nameof(request.AdminPermissionLevel),
                request.AdminPermissionLevel, 
                "Can be only BonusSupport, BonusManagers, BonusConfigurationAdmin or System")
        };
        var result = await ongoingBonusAllocationValidator.CanAllocateOngoingBonus(
            bonusConfiguration,
            request.UserRoleId,
            maxAllowedPercentage,
            token);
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
}