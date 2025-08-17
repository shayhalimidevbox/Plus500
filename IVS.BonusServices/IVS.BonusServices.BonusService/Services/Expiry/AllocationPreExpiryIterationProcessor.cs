using IVS.BonusServices.BonusService.Client.Enums;
using IVS.BonusServices.BonusService.Model.Allocation;

namespace IVS.BonusServices.BonusService.Services.Expiry;

public interface IAllocationPreExpiryIterationProcessor
{
    Task ExecuteAsync(string taskId, DateTime startNotificationWindow, TimeSpan interval, CancellationToken token);
    Task SendPreExpiryNotificationsAsync(DateTime startNotificationWindow, TimeSpan interval, CancellationToken token);
}

public class AllocationPreExpiryIterationProcessor : IAllocationPreExpiryIterationProcessor
{
    private readonly IBonusAllocationService _bonusAllocationService;
    private readonly ITaskRunRegistry _taskRunRegistry;
    private readonly INotificationProcessor _notificationProcessor;
    private const int PRE_EXPIRY_NOTIFICATION_DAYS = 7;

    public AllocationPreExpiryIterationProcessor(IBonusAllocationService bonusAllocationService, ITaskRunRegistry taskRunRegistry, INotificationProcessor notificationProcessor)
    {
        _bonusAllocationService = bonusAllocationService;
        _taskRunRegistry = taskRunRegistry;
        _notificationProcessor = notificationProcessor;
    }

    public async Task ExecuteAsync(string taskId, DateTime startNotificationWindow, TimeSpan interval, CancellationToken token)
    {
        
        if (!await _taskRunRegistry.TryRegisterForTaskRunAsync(taskId, interval, token))
        {
            return;
        }

        await SendPreExpiryNotificationsAsync(startNotificationWindow, interval, token);
    }

    public async Task SendPreExpiryNotificationsAsync(DateTime startNotificationWindow, TimeSpan interval, CancellationToken token)
    {
        var endNotificationWindow = startNotificationWindow.Add(interval);
        var getFilteredResult = await _bonusAllocationService.GetFilteredAsync(new GetBonusAllocationsFilteredRequest()
            {
                Status = EBonusAllocationStatusExtensions.Active
            }, token);
        var activeAllocationsWithExpiryDate = getFilteredResult.Records!
            .Where(allocation => allocation.BonusAllocation.ExpiryDate != null);
        
        // Group allocations by user and expiry date for InitialDeposit bonuses
        var initialDepositAllocations = activeAllocationsWithExpiryDate
            .Where(allocation => allocation.BonusConfigurationLog.EventType == EBonusEventType.InitialDeposit)
            .Where(allocation => IsInsidePreExpiryNotificationWindow(allocation.BonusAllocation.ExpiryDate!.Value, startNotificationWindow, endNotificationWindow))
            .GroupBy(allocation => new { allocation.BonusAllocation.UserRoleId, allocation.BonusAllocation.ExpiryDate })
            .ToList();

        // Handle grouped InitialDeposit allocations
        foreach (var group in initialDepositAllocations)
        {
            var allocations = group.ToList();
            if (allocations.Count == 2 && 
                allocations.Any(a => !string.IsNullOrEmpty(a.BonusConfigurationLog.BonusCode)) &&
                allocations.Any(a => string.IsNullOrEmpty(a.BonusConfigurationLog.BonusCode)))
            {
                // Special case: user has both bonus code and non-bonus code allocations with same expiry date
                await _notificationProcessor.SendBonusPreExpiryNotificationForMultipleAllocationsAsync(
                    allocations, EBonusEventType.InitialDeposit, token);
            }
            else
            {
                // Send individual notifications for each allocation
                foreach (var allocation in allocations)
                {
                    await _notificationProcessor.SendBonusPreExpiryNotificationAsync(allocation.BonusAllocation,
                        allocation.BonusConfigurationLog.EventType, token);
                }
            }
        }

        // Handle all other bonus types (non-InitialDeposit) individually
        var otherAllocations = activeAllocationsWithExpiryDate
            .Where(allocation => allocation.BonusConfigurationLog.EventType != EBonusEventType.InitialDeposit)
            .Where(allocation => IsInsidePreExpiryNotificationWindow(allocation.BonusAllocation.ExpiryDate!.Value, startNotificationWindow, endNotificationWindow));

        foreach (var allocation in otherAllocations)
        {
            await _notificationProcessor.SendBonusPreExpiryNotificationAsync(allocation.BonusAllocation,
                allocation.BonusConfigurationLog.EventType, token);
        }
    }

    private bool IsInsidePreExpiryNotificationWindow(DateTime expiryDate, DateTime startNotificationWindow, DateTime endNotificationWindow)
    {
        var preExpiryDate = expiryDate.AddDays(-PRE_EXPIRY_NOTIFICATION_DAYS);
        return startNotificationWindow < preExpiryDate && preExpiryDate < endNotificationWindow;
    }
}