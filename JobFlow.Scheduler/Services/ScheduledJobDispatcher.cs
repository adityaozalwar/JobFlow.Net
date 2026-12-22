using JobFlow.Application.Interfaces.IRepository;
using JobFlow.Core.Enums;
using JobFlow.Core.Models;
using JobFlow.Scheduler.Jobs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Quartz;

namespace JobFlow.Scheduler.Services;

public class ScheduledJobDispatcher : IHostedService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ISchedulerFactory _schedulerFactory;
    private IScheduler? _scheduler;

    public ScheduledJobDispatcher(IServiceScopeFactory scopeFactory, ISchedulerFactory schedulerFactory)
    {
        _scopeFactory = scopeFactory;
        _schedulerFactory = schedulerFactory;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _scheduler = await _schedulerFactory.GetScheduler(cancellationToken);

        using var scope = _scopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IScheduledJobRepository>();
        var scheduledJobs = await repository.GetAllActiveScheduledJobs();

        foreach (var scheduledJob in scheduledJobs)
        {
            try
            {
                IJobDetail job = CreateJob(scheduledJob);
                IReadOnlyCollection<ITrigger> triggers = new ITrigger[] { CreateTrigger(scheduledJob) };

                await _scheduler.ScheduleJob( job, triggers, new ScheduleJobOptions { Replace = true }, cancellationToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error scheduling job {scheduledJob.Id}: {ex}");
            }
        }

        await _scheduler.Start(cancellationToken);
        
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_scheduler is not null)
        {
            await _scheduler.Shutdown(waitForJobsToComplete: true, cancellationToken: cancellationToken);
        }
    }

    private static IJobDetail CreateJob(ScheduledJob scheduledJob)
    {
        var jobKey = new JobKey(scheduledJob.Id.ToString(), scheduledJob.UserId);
        return JobBuilder.Create<ScheduleBatchJob>()
            .WithIdentity(jobKey)
            .UsingJobData("job_name", scheduledJob.Name)
            .UsingJobData("job_type", scheduledJob.JobType.ToString())
            .Build();
    }

    private static ITrigger CreateTrigger(ScheduledJob scheduledJob)
    {
        var triggerKey = new TriggerKey($"trigger_{scheduledJob.Id}", scheduledJob.UserId);
        var builder = TriggerBuilder.Create().WithIdentity(triggerKey);

        switch (scheduledJob.TriggerType)
        {
            case TriggerType.Immediate:
                return builder.StartNow().Build();

            case TriggerType.Scheduled:
                if (!scheduledJob.ScheduledAt.HasValue)
                {
                    throw new InvalidOperationException("ScheduledAt is required for Scheduled trigger.");
                }

                return builder.StartAt(scheduledJob.ScheduledAt.Value).Build();

            case TriggerType.Cron:
                if (string.IsNullOrWhiteSpace(scheduledJob.CronExpression))
                {
                    throw new InvalidOperationException("CronExpression is required for Cron trigger.");
                }

                var cronBuilder = CronScheduleBuilder.Create(scheduledJob.CronExpression);
                cronBuilder = cronBuilder.InTimeZone(TimeZoneInfo.FindSystemTimeZoneById("UTC"));
                cronBuilder = cronBuilder.WithMisfireInstruction(CronTriggerMisfireInstruction.DoNothing);
                
                return builder.WithSchedule(cronBuilder).Build();

            default:
                throw new NotSupportedException($"Unsupported trigger type: {scheduledJob.TriggerType}");
        }
    }
}