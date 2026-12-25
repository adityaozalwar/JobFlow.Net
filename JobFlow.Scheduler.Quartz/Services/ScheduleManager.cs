using JobFlow.Application.Interfaces.IService;
using JobFlow.Core.Enums;
using JobFlow.Core.Models;
using JobFlow.Scheduler.Quartz.Interfaces;
using Quartz;

namespace JobFlow.Scheduler.Quartz.Services;

public class ScheduleManager : IScheduleManager
{
    private readonly ISchedulerFactory _factory;

    public ScheduleManager(ISchedulerFactory factory)
    {
        _factory = factory;
    }

    public async Task AddOrUpdateAsync(ScheduledJob job, CancellationToken ct = default)
    {
        var scheduler = await _factory.GetScheduler(ct);
        ITrigger[] triggers = [ScheduledJobDefinitions.CreateTrigger(job)];

        await scheduler.ScheduleJob(ScheduledJobDefinitions.CreateJob(job), triggers,
            new ScheduleJobOptions { Replace = true }, ct);
    }

    public async Task RemoveAsync(ScheduledJob job, CancellationToken ct = default)
    {
        var scheduler = await _factory.GetScheduler(ct);
        await scheduler.DeleteJob(ScheduledJobDefinitions.JobKeyFor(job), ct);
    }

    public async Task SyncAsync(ScheduledJob job, CancellationToken ct = default)
    {
        if (job.TriggerType == TriggerType.Immediate) return;
        if (job.TriggerType == TriggerType.Scheduled && job.ScheduledAt.HasValue)
        {
            DateTimeOffset runAt = job.ScheduledAt.Value;
            if (runAt <= DateTimeOffset.UtcNow) return;
        }

        await AddOrUpdateAsync(job, ct);
    }

    public async Task AddIfMissingAsync(ScheduledJob job, CancellationToken ct = default)
    {
        // A finished one-time job is no longer in Quartz, so "missing" must not mean "run again".
        if (job.TriggerType == TriggerType.Immediate) return;
        if (job.TriggerType == TriggerType.Scheduled && job.ScheduledAt.HasValue)
        {
            DateTimeOffset runAt = job.ScheduledAt.Value;
            if (runAt <= DateTimeOffset.UtcNow) return;
        }

        var scheduler = await _factory.GetScheduler(ct);
        if (await scheduler.Exists(ScheduledJobDefinitions.JobKeyFor(job), ct)) return;

        await AddOrUpdateAsync(job, ct);
    }

    public bool IsValidCron(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
            throw new ArgumentException("Cron expression cannot be empty.");

        if (!CronExpression.TryParse(expression, out _))
            throw new ArgumentException($"Invalid cron expression: {expression}");

        return true;
    }

}
 
