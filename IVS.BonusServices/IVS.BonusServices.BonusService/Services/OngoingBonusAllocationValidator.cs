using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.BonusServices.BonusService.Model.Configuration;
using IVS.BonusServices.BonusService.Repositories;
using IVS.BonusServices.IvsMediator.Client.ClientApi.NotificationsApi;
using IVS.FuturesTradingServices.Enums;
using IVS.FuturesTradingServices.FuturesTradingService.Client;
using IVS.FuturesTradingServices.FuturesTradingService.Client.Api.BackOffice.Commissions;

namespace IVS.BonusServices.BonusService.Services;

public interface IOngoingBonusAllocationValidator
{
    Task<CanAllocateOngoingBonusResult> CanAllocateOngoingBonus(
        BonusConfiguration bonusConfiguration,
        long userRoleId, 
        decimal? maxAllowedPercentage, 
        CancellationToken token);
}

public class OngoingBonusAllocationValidator(
    IBonusAllocationRepository allocationRepository,
    IFuturesTradingServiceClient futuresTradingServiceClient,
    INotificationProcessor _notificationProcessor) 
    : IOngoingBonusAllocationValidator
{
    private const decimal ALERT_THRESHOLD = 0.3m;
    
    public async Task<CanAllocateOngoingBonusResult> CanAllocateOngoingBonus(
        BonusConfiguration bonusConfiguration,
        long userRoleId, 
        decimal? maxAllowedPercentage, 
        CancellationToken token)
    {
        var bonusAmount = bonusConfiguration.BonusAmountInUsd;
        var bonusConfigurationId = bonusConfiguration.BonusConfigurationId;
        var maxBonusCountPerUser = bonusConfiguration.MaxBonusCountPerUser;
        var totalCommissionRequest = new CommissionFilterOptionsApi
        {
            From = DateTime.UtcNow.AddDays(-30),
            To = DateTime.UtcNow,
            UserRoleId = userRoleId,
            CommissionTypes =
            [
                ECommissionType.Plus500TradingCommission,
                ECommissionType.ExchangeTradingCommission,
                ECommissionType.NfaTradingCommission
            ]
        };
        
        var totalBonusesRequest = new CommissionFilterOptionsApi
        {
            From = DateTime.UtcNow.AddDays(-30),
            To = DateTime.UtcNow,
            UserRoleId = userRoleId,
            CommissionTypes =
            [
                ECommissionType.RefundTradingCommission
            ]
        };
        var totalBonusesResult = await futuresTradingServiceClient.BackOffice.GetTotalCommissionByFilterAsync(totalBonusesRequest, token);
        if (!totalBonusesResult.IsSuccess)
        {
            return new CanAllocateOngoingBonusResult
            {
                IsSuccess = false,
                ErrorMessage = totalBonusesResult.ErrorMessage,
                ErrorType = totalBonusesResult.ErrorType
            };
        }

        if (maxAllowedPercentage is not null)
        {
            var totalCommissionsResult = await futuresTradingServiceClient.BackOffice.GetTotalCommissionByFilterAsync(totalCommissionRequest, token);
            if (!totalCommissionsResult.IsSuccess)
            {
                return new CanAllocateOngoingBonusResult
                {
                    IsSuccess = false,
                    ErrorMessage = totalCommissionsResult.ErrorMessage,
                    ErrorType = totalCommissionsResult.ErrorType
                };
            }

            var totalCommissions = totalCommissionsResult.TotalCommissionInUsd!.Value - totalBonusesResult.TotalCommissionInUsd!.Value;
        
            if (bonusAmount <= 0)
            {
                return new CanAllocateOngoingBonusResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Bonus amount must be greater than 0!",
                    ErrorType = EGeneralErrorType.ValidationError
                };
            }
        
            if (bonusAmount > totalCommissions * maxAllowedPercentage / 100)
            {
                return new CanAllocateOngoingBonusResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Bonus amount is more than allowed percentage from the commissions in the last 30 days!",
                    ErrorType = EGeneralErrorType.ValidationError
                };
            }
        
            if (bonusAmount > totalCommissions * ALERT_THRESHOLD)
            {
                await _notificationProcessor.SendViolationAlertAsync(new SendViolationAlertRequestApi
                {
                    UserRoleId = userRoleId,
                    BonusAmount = bonusAmount,
                    TotalCommissions = totalCommissions
                }, token);
            }
        }
        
        var getBonusAllocationsFilteredRequest = new GetBonusAllocationsFilteredRequest
        {
            UserRoleId = userRoleId,
            BonusConfigurationId = bonusConfigurationId
        };
        var getBonusAllocationsFilteredResult = await allocationRepository.GetFilteredAsync(getBonusAllocationsFilteredRequest, token);
        
        if (getBonusAllocationsFilteredResult.Records != null && 
            getBonusAllocationsFilteredResult.Records?.Count >= maxBonusCountPerUser)
        {
            return new CanAllocateOngoingBonusResult
            {
                IsSuccess = false,
                ErrorMessage = "User has reached the maximum number of bonuses from this configuration!",
                ErrorType = EGeneralErrorType.ValidationError
            };
        }
        
        return new CanAllocateOngoingBonusResult
        {
            IsSuccess = true
        };
    }
}

public class CanAllocateOngoingBonusResult
{
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
    public EGeneralErrorType? ErrorType { get; set; }
}