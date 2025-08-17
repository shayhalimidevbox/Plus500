using IVS.BonusServices.BonusService.Services.Expiry;
using IVS.Logging;
using Quartz;

namespace IVS.BonusServices.BonusService.ScheduledTasks
{
    [DisallowConcurrentExecution]
    public class ExpireBonusAllocations : IJob
    {
        public const string TASK_ID = "expiry";
        public static readonly TimeSpan Interval = TimeSpan.FromHours(2); 
        private readonly ILogger<ExpireBonusAllocations> _logger;
        private readonly IServiceProvider _serviceProvider;

        public ExpireBonusAllocations(ILogger<ExpireBonusAllocations> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }
        public async Task Execute(IJobExecutionContext context)
        {
            _logger.LogInformation("Expire Bonus Allocation Task - Started");
            try
            {
                using var scope = _serviceProvider.CreateScope();
                await scope.ServiceProvider.GetRequiredService<IAllocationExpiryIterationProcessor>()
                    .ExecuteAsync(TASK_ID, Interval, context.CancellationToken);
                _logger.LogInformation("Expire Bonus Allocation Task - Finished");
            }
            catch (Exception ex)
            {
                _logger.LogInformation(new StructuredLog("Expire Bonus Allocation Task - Finished").AddException(ex));
            }
        }
    }
}
