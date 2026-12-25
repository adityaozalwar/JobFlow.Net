using System.ComponentModel.DataAnnotations;
using JobFlow.Application.DTOs;
using JobFlow.Application.Interfaces.IRepository;
using JobFlow.Application.Interfaces.IService;
using JobFlow.Core.Enums;
using JobFlow.Core.Models;

// Keep your existing usings for ScheduledJob and IScheduledJobRepository

namespace JobFlow.Application.Services;

public class ScheduledJobService : IScheduledJobService
{
    private readonly IScheduledJobRepository _repository;

    private readonly IScheduleManager _scheduleManager;

    public ScheduledJobService(IScheduledJobRepository repository, IScheduleManager scheduleManager)
    {
        _repository = repository;
        _scheduleManager = scheduleManager;
    }

    public async Task<IReadOnlyList<ScheduledJob>> GetAllAsync(string userId, CancellationToken ct)
    {
        return await _repository.GetAllScheduledJobsByUserAsync(userId, ct);
    }

    public async Task<ScheduledJob?> GetByIdAsync(int id, string userId, CancellationToken ct)
    {
        return await _repository.GetByIdAsync(id, userId, ct);
    }

    public async Task<ScheduledJob> CreateAsync(CreateScheduleJobRequest request, string userId, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        var job = new ScheduledJob
        {
            UserId = userId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        Apply(job, request.JobName, request.JobType, request.TriggerType,
              request.ScheduledAt, request.CronExpression);
        EnsureNotInPast(job);

        await _repository.AddOrUpdateAsync(job, ct);
        // The job is saved, so a client disconnect must not cancel the scheduling
        await _scheduleManager.AddOrUpdateAsync(job, CancellationToken.None);
        return job;
    }

    public async Task<ScheduledJob?> UpdateAsync(int id, UpdateScheduleJobRequest request, string userId, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Id != id)
            throw new ValidationException("Route id and request id do not match.");

        var job = await _repository.GetByIdAsync(id, userId, ct);
        if (job is null)
            return null;

        var previousType = job.TriggerType;

        Apply(job, request.JobName, request.JobType, request.TriggerType,
              request.ScheduledAt, request.CronExpression);
        job.IsActive = request.IsActive;

        // Inactive jobs may keep a past time, e.g. renaming a completed job
        if (job.IsActive)
            EnsureNotInPast(job);

        await _repository.AddOrUpdateAsync(job, ct);

        if (!job.IsActive)
            await _scheduleManager.RemoveAsync(job, CancellationToken.None);
        // Editing an Immediate job must not run it again
        else if (!(previousType == TriggerType.Immediate && job.TriggerType == TriggerType.Immediate))
            await _scheduleManager.AddOrUpdateAsync(job, CancellationToken.None);

        return job;
    }

    public async Task<ScheduledJob?> SetActiveAsync(int id, bool isActive, string userId, CancellationToken ct)
    {
        var job = await _repository.GetByIdAsync(id, userId, ct);
        if (job is null)
            return null;

        if (job.IsActive == isActive)
            return job;

        job.IsActive = isActive;
        if (isActive)
            EnsureNotInPast(job);

        await _repository.AddOrUpdateAsync(job, ct);

        if (isActive)
            await _scheduleManager.AddOrUpdateAsync(job, CancellationToken.None);
        else
            await _scheduleManager.RemoveAsync(job, CancellationToken.None);

        return job;
    }

    public async Task DeleteAsync(int id, string userId, CancellationToken ct)
    {
        var job = await _repository.GetByIdAsync(id, userId, ct);
        if (job is null)
            return;

        await _scheduleManager.RemoveAsync(job, ct);
        await _repository.RemoveAsync(job, ct);
    }

    private void Apply(
        ScheduledJob job,
        string name,
        ScheduleJob jobType,
        TriggerType triggerType,
        DateTimeOffset? scheduledAt,
        string? cronExpression)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ValidationException("Job name is required.");

        name = name.Trim();
        if (name.Length > 200)
            throw new ValidationException("Job name cannot exceed 200 characters.");

        if (!Enum.IsDefined(jobType))
            throw new ValidationException("Invalid job type.");

        switch (triggerType)
        {
            case TriggerType.Immediate:
                job.ScheduledAt = null;
                job.CronExpression = null;
                break;

            case TriggerType.Scheduled:
                if (scheduledAt is null)
                    throw new ValidationException("ScheduledAt is required for a scheduled job.");
                job.ScheduledAt = scheduledAt.Value.UtcDateTime;
                job.CronExpression = null;
                break;

            case TriggerType.Cron:
                if (string.IsNullOrWhiteSpace(cronExpression))
                    throw new ValidationException("CronExpression is required for a cron job.");
                if (cronExpression.Trim().Length > 200)
                    throw new ValidationException("CronExpression cannot exceed 200 characters.");
                if (!_scheduleManager.IsValidCron(cronExpression.Trim()))
                    throw new ValidationException("A valid cron expression is required.");
                job.CronExpression = cronExpression.Trim();
                job.ScheduledAt = null;
                break;

            default:
                throw new ValidationException("Invalid trigger type.");
        }

        job.Name = name;
        job.JobType = jobType;
        job.TriggerType = triggerType;
    }

    private static void EnsureNotInPast(ScheduledJob job)
    {
        if (job.TriggerType == TriggerType.Scheduled && job.ScheduledAt <= DateTime.UtcNow)
            throw new ValidationException("ScheduledAt must be in the future.");
    }
}