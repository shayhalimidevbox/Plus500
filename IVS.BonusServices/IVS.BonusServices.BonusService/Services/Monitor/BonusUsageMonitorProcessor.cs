using IVS.BonusServices.BonusService.Model.Allocation;
using IVS.BonusServices.BonusService.Repositories;
using IVS.BonusServices.IvsMediator.Client.ClientApi.NotificationsApi;
using IVS.FuturesTradingServices.FuturesTradingService.Client;
using IVS.FuturesTradingServices.FuturesTradingService.Client.Api.BackOffice.Commissions;

namespace IVS.BonusServices.BonusService.Services.Monitor;

public interface IBonusUsageMonitorProcessor
{
    Task ExecuteAsync(string taskId, TimeSpan interval, CancellationToken token);
}

public class BonusUsageMonitorProcessor(
    ITaskRunRegistry taskRunRegistry,
    ILogger<BonusUsageMonitorProcessor> logger,
    IFuturesTradingServiceClient futuresTradingServiceClient,
    INotificationProcessor notificationProcessor,
    IBonusAllocationRepository allocationRepository) : 
    IBonusUsageMonitorProcessor
{
    private const decimal ALERT_THRESHOLD = 0.3m;
    
    public async Task ExecuteAsync(string taskId, TimeSpan interval, CancellationToken token)
    {
        if (!await taskRunRegistry.TryRegisterForTaskRunAsync(taskId, interval, token))
        {
            return;
        }
        await MonitorBonusUsage(token);
    }

    private async Task MonitorBonusUsage(CancellationToken token)
    {
        var utcNow = DateTime.UtcNow;
        var to = new DateTime(utcNow.Year, utcNow.Month, 1);
        var from = to.AddMonths(-1);
        
        var getBonusAllocationsLogRequest = new GetLogsTotalAmountByFilterRequest
        {
            From = from,
            To = to
        };
        decimal totalUsedBonusesInUserCurrency;
        try
        {
            totalUsedBonusesInUserCurrency = await allocationRepository.GetLogsTotalAmountByFilter(getBonusAllocationsLogRequest, token);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Failed to get bonus allocations log.");
            return;
        }

        var totalCommissionsResultApi = await futuresTradingServiceClient.BackOffice.GetTotalCommissionByFilterAsync(
            new CommissionFilterOptionsApi
            {
                From = from,
                To = to,
            }, 
            token);
        if (!totalCommissionsResultApi.IsSuccess)
        {
            logger.LogError($"Failed to get total commissions by filter. Error: {totalCommissionsResultApi.ErrorMessage}");
            return;
        }
        var totalCommissionInUsd = totalCommissionsResultApi.TotalCommissionInUsd!.Value;
        
        // Todo: Tack both amounts in Usd
        // Assume USD is the only currency user currency used 
        if (totalUsedBonusesInUserCurrency > totalCommissionInUsd * ALERT_THRESHOLD)
        {
            await notificationProcessor.SendUsageAlertAsync(new SendUsageAlertRequest
            {
                TotalCommissions = totalCommissionInUsd,
                TotalUsedBonuses = totalUsedBonusesInUserCurrency,
                BonusesPercentage = totalUsedBonusesInUserCurrency / totalCommissionInUsd
            }, token);
        }
    }
}