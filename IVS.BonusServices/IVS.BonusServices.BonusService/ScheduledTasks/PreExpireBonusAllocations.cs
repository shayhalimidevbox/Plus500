using IVS.BonusServices.BonusService.Services.Expiry;
using IVS.Logging;
using Quartz;

namespace IVS.BonusServices.BonusService.ScheduledTasks
{
    [DisallowConcurrentExecution]
    public class PreExpireBonusAllocations : IJob
    {
        public const string TASK_ID = "preExpiry";
        public static readonly TimeSpan Interval = TimeSpan.FromHours(2);
        private readonly ILogger<PreExpireBonusAllocations> _logger;
        private readonly IServiceProvider _serviceProvider;

        public PreExpireBonusAllocations(ILogger<PreExpireBonusAllocations> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }
        public async Task Execute(IJobExecutionContext context)
        {
           
            _logger.LogInformation("PreExpire Bonus Allocation Task - Started");
            try
            {
                using var scope = _serviceProvider.CreateScope();
                await scope.ServiceProvider.GetRequiredService<IAllocationPreExpiryIterationProcessor>()
                    .ExecuteAsync(TASK_ID, context.ScheduledFireTimeUtc!.Value.DateTime, Interval, context.CancellationToken);
                _logger.LogInformation("PreExpire Bonus Allocation Task - Finished");
            }
            catch (Exception ex)
            {
                _logger.LogInformation(new StructuredLog("PreExpire Bonus Allocation Task - Finished").AddException(ex));
            }
        }
    }
}
