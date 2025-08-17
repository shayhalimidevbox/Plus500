using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Clients;
using IVS.BonusServices.BonusService.Configuration;
using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.BonusServices.IvsMediator.Client.ClientApi;
using IVS.BonusServices.IvsMediator.Client.ClientApi.NotificationsApi;
using IVS.Logging;
using Microsoft.Extensions.Options;

namespace IVS.BonusServices.BonusService.Services;
public interface INotificationProcessor
{
    Task SendBonusExpiryNotificationAsync(BonusAllocation allocation, EBonusEventType eventType,
        CancellationToken token);
    Task SendBonusAllocationNotificationAsync(BonusAllocation allocation, 
        EBonusType bonusType, EBonusEventType eventType, CancellationToken token);
    Task SendBonusPreExpiryNotificationAsync(BonusAllocation allocation, EBonusEventType eventType,
        CancellationToken token);
    Task SendBonusPreExpiryNotificationForMultipleAllocationsAsync(IEnumerable<BonusAllocationBundle> allocations, 
        EBonusEventType eventType, CancellationToken token);
    Task SendViolationAlertAsync(SendViolationAlertRequestApi requestApi, CancellationToken token);
    Task SendUsageAlertAsync(SendUsageAlertRequest request, CancellationToken token);
}

public class NotificationProcessor : INotificationProcessor
{
    private readonly IIvsMediatorServiceClient _mediatorClient;
    private readonly IIvsUserManagementClient _userManagementClient;
    private readonly ILogger<NotificationProcessor> _logger;
    private readonly IOptions<BonusServiceConfiguration> _bonusServiceConfigurationOptions;

    public NotificationProcessor(
        IIvsMediatorServiceClient mediatorClient, 
        IIvsUserManagementClient userManagementClient, 
        ILogger<NotificationProcessor> logger, 
        IOptions<BonusServiceConfiguration> bonusServiceConfigurationOptions)
    {
        _mediatorClient = mediatorClient;
        _userManagementClient = userManagementClient;
        _logger = logger;
        _bonusServiceConfigurationOptions = bonusServiceConfigurationOptions;
    }

    public async Task SendBonusExpiryNotificationAsync(BonusAllocation allocation, EBonusEventType eventType,
        CancellationToken token)
    {
        var userRoleInfo = await GetUserRoleNotificationInfoAsync(allocation, token);
        if (userRoleInfo == null)
        {
            return;
        }

        if (allocation.ExpiryDate == null)
        {
            _logger.Error(StructuredLog.Message($"failed to send expiry notification! Expiry date is null")
                .AddUserRoleId(allocation.UserRoleId)
                .AddLogPart(StructuredLogKey.ID, allocation.BonusAllocationId));
            return;
        }
        var result = await _mediatorClient.Notifications.SendBonusExpiryNotificationAsync(new SendExpiryNotificationRequestApi()
        {
            CreationDate = allocation.CreationDate,
            RemainingAmountInUserCurrency = allocation.RemainingAmountInUserCurrency,
            ExpiryDate = allocation.ExpiryDate.Value,
            NotificationId = Guid.NewGuid(),
            NotificationTypeName = $"Bonus_{eventType}_Expiry_FW",
            UserRoleNotificationInfo = userRoleInfo
        }, token);
        if (!result.IsSuccess)
        {
            _logger.Error(StructuredLog.Message($"failed to send expiry notification: {result.ErrorMessage}")
                .AddUserRoleId(allocation.UserRoleId)
                .AddLogPart(StructuredLogKey.ID, allocation.BonusAllocationId));
        }
    }

    public async Task SendBonusAllocationNotificationAsync(BonusAllocation allocation, 
        EBonusType bonusType, EBonusEventType eventType, CancellationToken token)
    {
        var userRoleInfo = await GetUserRoleNotificationInfoAsync(allocation, token);
        if (userRoleInfo == null)
        {
            return;
        }
        var result = await _mediatorClient.Notifications.SendBonusAllocationNotificationAsync(new SendAllocationNotificationRequestApi()
        {
            ExpiryDate = allocation.ExpiryDate,
            BonusAmountInUserCurrency = allocation.BonusAmountInUserCurrency,
            NotificationId = Guid.NewGuid(),
            NotificationTypeName = $"Bonus_{bonusType}_{eventType}_Allocation_FW",
            UserRoleNotificationInfo = userRoleInfo
        }, token);
        if (!result.IsSuccess)
        {
            _logger.Error(StructuredLog.Message($"failed to send allocation notification: {result.ErrorMessage}")
                .AddUserRoleId(allocation.UserRoleId)
                .AddLogPart(StructuredLogKey.ID, allocation.BonusAllocationId));
        }
    }

    public async Task SendBonusPreExpiryNotificationAsync(BonusAllocation allocation, EBonusEventType eventType,
        CancellationToken token)
    {
        var userRoleInfo = await GetUserRoleNotificationInfoAsync(allocation, token);
        if (userRoleInfo == null)
        {
            return;
        }
        var result = await _mediatorClient.Notifications.SendBonusPreExpiryNotificationAsync(new SendPreExpiryNotificationRequestApi()
        {
            RemainingAmountInUserCurrency = allocation.RemainingAmountInUserCurrency,
            NotificationId = Guid.NewGuid(),
            NotificationTypeName = $"Bonus_{eventType}_PreExpiry_FW",
            UserRoleNotificationInfo = userRoleInfo,
            ExpiryDate = allocation.ExpiryDate!.Value
        }, token);
        if (!result.IsSuccess)
        {
            _logger.Error(StructuredLog.Message($"failed to send pre expiry notification: {result.ErrorMessage}")
                .AddUserRoleId(allocation.UserRoleId)
                .AddLogPart(StructuredLogKey.ID, allocation.BonusAllocationId));
        }
    }

    public async Task SendBonusPreExpiryNotificationForMultipleAllocationsAsync(IEnumerable<BonusAllocationBundle> allocations, 
        EBonusEventType eventType, CancellationToken token)
    {
        var allocationsList = allocations.ToList();
        if (!allocationsList.Any())
        {
            return;
        }

        // Use the first allocation to get user role info (all allocations should have the same UserRoleId)
        var firstAllocation = allocationsList.First();
        var userRoleInfo = await GetUserRoleNotificationInfoAsync(firstAllocation.BonusAllocation, token);
        if (userRoleInfo == null)
        {
            return;
        }

        // Calculate total remaining amount from all allocations
        var totalRemainingAmount = allocationsList.Sum(a => a.BonusAllocation.RemainingAmountInUserCurrency);
        
        // Use the expiry date from the first allocation (all should have the same expiry date)
        var expiryDate = firstAllocation.BonusAllocation.ExpiryDate!.Value;

        var result = await _mediatorClient.Notifications.SendBonusPreExpiryNotificationAsync(new SendPreExpiryNotificationRequestApi()
        {
            RemainingAmountInUserCurrency = totalRemainingAmount,
            NotificationId = Guid.NewGuid(),
            NotificationTypeName = $"Bonus_{eventType}_PreExpiry_FW",
            UserRoleNotificationInfo = userRoleInfo,
            ExpiryDate = expiryDate
        }, token);
        
        if (!result.IsSuccess)
        {
            _logger.Error(StructuredLog.Message($"failed to send pre expiry notification for multiple allocations: {result.ErrorMessage}")
                .AddUserRoleId(firstAllocation.BonusAllocation.UserRoleId)
                .AddLogPart(StructuredLogKey.ID, string.Join(",", allocationsList.Select(a => a.BonusAllocation.BonusAllocationId))));
        }
    }

    public async Task SendViolationAlertAsync(SendViolationAlertRequestApi requestApi, CancellationToken token)
    {
        var result = await _mediatorClient.Notifications.SendGeneralEmailFromAdminAsync(new SendGeneralEmailFromAdminRequestApi
        {
            EmailAddresses = _bonusServiceConfigurationOptions.Value.ViolationAlertConfiguration.Emails,
            Subject = "PFPOngoingBonusAmountViolation",
            Body = $"PFPOngoingBonusAmountViolation: User Role {requestApi.UserRoleId} was granted with a bonus amount " +
                   $"{requestApi.BonusAmount}, note that in the past 30 days he spent {requestApi.TotalCommissions} commissions."
        }, token);
        if (!result.IsSuccess)
        {
            _logger.Error(StructuredLog
                .Message($"failed to send violation alert: {result.ErrorMessage}")
                .AddUserRoleId(requestApi.UserRoleId));
        }
    }

    public async Task SendUsageAlertAsync(SendUsageAlertRequest request, CancellationToken token)
    {
        var result = await _mediatorClient.Notifications.SendGeneralEmailFromAdminAsync(new SendGeneralEmailFromAdminRequestApi
        {
            EmailAddresses = _bonusServiceConfigurationOptions.Value.ViolationAlertConfiguration.Emails,
            Subject = "PFPOngoingBonusUsageAlert",
            Body = $"PFPOngoingBonusUsageAlert: In the last month total commissions were {request.TotalCommissions} " +
                   $"while used bonuses were {request.TotalUsedBonuses}. " +
                   $"Note that it is more than {request.BonusesPercentage}% of the total commissions."
        }, token);
        if (!result.IsSuccess)
        {
            _logger.Error(StructuredLog.Message($"failed to send usage alert: {result.ErrorMessage}"));
        }
    }

    private async Task<UserRoleNotificationInfoApi?> GetUserRoleNotificationInfoAsync(BonusAllocation allocation, CancellationToken token)
    {
        var userRoleInfo = await _userManagementClient.GetUserRoleInfoAsync((int)allocation.UserRoleId, token);

        if (!userRoleInfo.IsSuccess)
        {
            _logger.Error(StructuredLog.Message($"failed to retrieve userRoleInfo: {userRoleInfo.ErrorMessage}")
                .AddUserRoleId(allocation.UserRoleId)
                .AddLogPart(StructuredLogKey.ID, allocation.BonusAllocationId));
            return null;
        }

        return new UserRoleNotificationInfoApi()
        {
            ProductType = userRoleInfo.Content!.ProductType,
            CultureInfoName = userRoleInfo.Content.LanguageCode ?? "en-US",
            FirstName = userRoleInfo.Content.FirstName,
            UserId = userRoleInfo.Content.UserId,
            UserTimeZone = userRoleInfo.Content.TimeZone,
            UserRoleId = allocation.UserRoleId,
            CurrencyId = userRoleInfo.Content.CurrencyId,
            AddressCountryCode = userRoleInfo.Content.AddressCountryCode,
            LanguageCode = userRoleInfo.Content.LanguageCode
        };
    }
}
