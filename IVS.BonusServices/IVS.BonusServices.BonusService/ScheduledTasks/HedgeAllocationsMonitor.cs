using IVS.BonusServices.BonusService.Extensions;
using IVS.BonusServices.BonusService.Services;
using Quartz;
using IVS.Logging;

namespace IVS.BonusServices.BonusService.ScheduledTasks;

[DisallowConcurrentExecution]
public class HedgeAllocationsMonitor : IJob
{
    public const string TASK_ID = "hdgeAllocationsMonitor";
    public static readonly TimeSpan Interval = TimeSpan.FromHours(1);
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<HedgeAllocationsMonitor> _logger;

    public HedgeAllocationsMonitor(IServiceProvider serviceProvider, ILogger<HedgeAllocationsMonitor> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Hedge Bonus Allocation Task - Started");
        try
        {
            using var scope = _serviceProvider.CreateScope();
            await scope.ServiceProvider.GetRequiredService<IHedgeAllocationMonitorIteration>().ExecuteAsync(Interval, context.CancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogInformation(new StructuredLog("Hedge Bonus Allocation Task - Finished").AddException(ex));
        }
    }
}

public interface IHedgeAllocationMonitorIteration
{
    Task ExecuteAsync(TimeSpan interval, CancellationToken token);
}

public class HedgeAllocationMonitorIteration : IHedgeAllocationMonitorIteration
{
    private readonly IBonusAllocationHedge _allocationHedge;
    private readonly ITaskRunRegistry _taskRunRegistry;
    private readonly ILogger<HedgeAllocationMonitorIteration> _logger;
    private const decimal WARNING_LIMIT = 0.7M;

    public HedgeAllocationMonitorIteration(IBonusAllocationHedge allocationHedge, ITaskRunRegistry taskRunRegistry, ILogger<HedgeAllocationMonitorIteration> logger)
    {
        _allocationHedge = allocationHedge;
        _taskRunRegistry = taskRunRegistry;
        _logger = logger;
    }


    public async Task ExecuteAsync(TimeSpan interval, CancellationToken token)
    {
        if (!await _taskRunRegistry.TryRegisterForTaskRunAsync(HedgeAllocationsMonitor.TASK_ID, interval, token))
        {
            return;
        }
        var hedgeCache = _allocationHedge.GetCurrentAllocationHedge();
        foreach (var configurationAllocations in hedgeCache.BonusAllocationsPerBonusType.Values)
        {
            foreach (var configurationAllocation in configurationAllocations)
            {
                if (configurationAllocation.Value.MaxAllocationAmountInUsd == null)
                {
                    continue;
                }

                var usedCapacity = configurationAllocation.Value.AllocatedAmountInUsd /
                                   configurationAllocation.Value.MaxAllocationAmountInUsd.Value;
                if (usedCapacity > WARNING_LIMIT)
                {
                    _logger.LogInformation(StructuredLog.Message($"BONUS_HEDGE_WARNING, Current BonusConfigurationId: {configurationAllocation.Key} Usage is: {usedCapacity}"));
                }
            }
        }
    }
}