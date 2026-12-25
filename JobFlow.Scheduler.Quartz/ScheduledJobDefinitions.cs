using JobFlow.Core.Enums;
using JobFlow.Core.Models;
using JobFlow.Scheduler.Quartz.Jobs;
using Quartz;

namespace JobFlow.Scheduler.Quartz;

public static class ScheduledJobDefinitions
{
    public static JobKey JobKeyFor(ScheduledJob job) => new(job.Id.ToString(), job.UserId);
 
    public static TriggerKey TriggerKeyFor(ScheduledJob job) => new($"trigger_{job.Id}", job.UserId);
 
    public static IJobDetail CreateJob(ScheduledJob job) =>
        JobBuilder.Create<ScheduleBatchJob>()  
            .WithIdentity(JobKeyFor(job))
            .UsingJobData("scheduled_job_id", job.Id.ToString())
            .UsingJobData("user_id", job.UserId)
            .UsingJobData("job_name", job.Name)
            .UsingJobData("job_type", job.JobType.ToString())
            .RequestRecovery()                  
            .Build();
 
    public static ITrigger CreateTrigger(ScheduledJob job)
    {
        var builder = TriggerBuilder.Create().WithIdentity(TriggerKeyFor(job));
 
        switch (job.TriggerType)
        {
            case TriggerType.Immediate:
                return builder.StartNow().Build();
 
            case TriggerType.Scheduled:
                if (!job.ScheduledAt.HasValue)
                    throw new InvalidOperationException("ScheduledAt is required for Scheduled trigger.");
                return builder.StartAt(job.ScheduledAt.Value).Build();
 
            case TriggerType.Cron:
                if (string.IsNullOrWhiteSpace(job.CronExpression))
                    throw new InvalidOperationException("CronExpression is required for Cron trigger.");
                var cron = CronScheduleBuilder.Create(job.CronExpression)
                    .InTimeZone(TimeZoneInfo.Utc)
                    .WithMisfireInstruction(CronTriggerMisfireInstruction.DoNothing);
                return builder.WithSchedule(cron).Build();
 
            default:
                throw new NotSupportedException($"Unsupported trigger type: {job.TriggerType}");
        }
    }
}

