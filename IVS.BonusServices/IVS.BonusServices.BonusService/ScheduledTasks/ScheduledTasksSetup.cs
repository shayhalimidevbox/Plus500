using Quartz;

namespace IVS.BonusServices.BonusService.ScheduledTasks;

public static class ScheduledTasksSetup
{
    public static void AddScheduledTasks(this IServiceCollection services)
    {
        services.AddQuartz(q =>
        {
            var timeNow = DateTimeOffset.Now;
            var closestMonth = new DateTime(timeNow.Year, timeNow.Month, 1).AddMonths(1);
            var bonusUsageMonitorKey = new JobKey(BonusUsageMonitorJob.TASK_ID);
            q.AddJob<BonusUsageMonitorJob>(opts => opts.WithIdentity(bonusUsageMonitorKey));
            q.AddTrigger(c => c.ForJob(bonusUsageMonitorKey)
                .WithIdentity("BonusUsageMonitorTrigger")
                .ForJob(bonusUsageMonitorKey)
                .StartNow()
                .StartAt(closestMonth) 
                .WithCalendarIntervalSchedule(builder => builder.WithIntervalInMonths(1)));
            
            var closestEvenHour = timeNow.AddHours(timeNow.Hour % 2);
            var expiryKey = new JobKey(ExpireBonusAllocations.TASK_ID);
            q.AddJob<ExpireBonusAllocations>(opts => opts.WithIdentity(expiryKey));
            q.AddTrigger(c => c.ForJob(expiryKey)
                .WithIdentity("ExpiryTrigger")
                .ForJob(expiryKey)
                .StartNow()
                .StartAt(DateBuilder
                    .EvenHourDateBefore(closestEvenHour)) // get the next even-hour (minutes and seconds zero ("00:00"))
                .WithSimpleSchedule(x => x
                    .WithInterval(ExpireBonusAllocations.Interval)
                    .RepeatForever()));

            var preExpiryKey = new JobKey(PreExpireBonusAllocations.TASK_ID);
            var closestOddHour = timeNow.AddHours(timeNow.Hour % 2 == 1 ? 0 : 1);
            q.AddJob<PreExpireBonusAllocations>(opts => opts.WithIdentity(preExpiryKey));
            q.AddTrigger(c => c.ForJob(preExpiryKey)
                .WithIdentity("PreExpiryTrigger")
                .ForJob(preExpiryKey)
                .StartNow()
                .StartAt(DateBuilder
                    .EvenHourDateBefore(closestOddHour))
                .WithSimpleSchedule(x => x
                    .WithInterval(PreExpireBonusAllocations.Interval)
                    .RepeatForever()));
            var hedgeAllocationsMonitorKey = new JobKey(HedgeAllocationsMonitor.TASK_ID);
            q.AddJob<HedgeAllocationsMonitor>(opts => opts.WithIdentity(hedgeAllocationsMonitorKey));
            q.AddTrigger(c => c.ForJob(hedgeAllocationsMonitorKey)
                .WithIdentity("HedgeAllocationsMonitorTrigger")
                .ForJob(hedgeAllocationsMonitorKey)
                .StartNow()
                .StartAt(DateBuilder
                    .FutureDate(10, IntervalUnit.Minute))
                .WithSimpleSchedule(x => x
                    .WithInterval(HedgeAllocationsMonitor.Interval)
                    .RepeatForever()));
        });
        services.AddQuartzHostedService(
            q =>
            {
                q.WaitForJobsToComplete = false;
                q.AwaitApplicationStarted = true;
            });
    }
}