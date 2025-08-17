using IVS.BonusServices.BonusService.Services.Monitor;
using IVS.Logging;
using Quartz;

namespace IVS.BonusServices.BonusService.ScheduledTasks;

[DisallowConcurrentExecution]
public class BonusUsageMonitorJob : IJob
{
    public const string TASK_ID = "bonusUsageMonitor";
    public static readonly TimeSpan Interval = TimeSpan.FromDays(20); 
    private readonly ILogger<BonusUsageMonitorJob> _logger;
    private readonly IServiceProvider _serviceProvider;
    
    public BonusUsageMonitorJob(ILogger<BonusUsageMonitorJob> logger, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }
    
    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Bonus Usage Monitor Task - Started");
        try
        {
            using var scope = _serviceProvider.CreateScope();
            await scope.ServiceProvider.GetRequiredService<IBonusUsageMonitorProcessor>()
                .ExecuteAsync(TASK_ID, Interval, context.CancellationToken);
            _logger.LogInformation("Bonus Usage Monitor Task - Finished");
        }
        catch (Exception ex)
        {
            _logger.LogError(new StructuredLog("Bonus Usage Monitor Task - Exception").AddException(ex));
        }
    }
}