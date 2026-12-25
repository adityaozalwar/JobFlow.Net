using JobFlow.Application.Interfaces.IRepository;
using JobFlow.Application.Interfaces.IService;
using JobFlow.Core.Enums;
using JobFlow.Core.Models;

namespace JobFlow.Application.Services;

public class BatchJobService : IBatchJobService
{
    private readonly IBatchJobRepository _repository;

    public BatchJobService(IBatchJobRepository repository)
    {
        _repository = repository;
    }

    public async Task<int?> CreateFromScheduleAsync(int scheduledJobId, bool isRecovery, CancellationToken ct)
    {
        var scheduled = await _repository.GetScheduledJobAsync(scheduledJobId, ct);

        if (scheduled is null || !scheduled.IsActive)
        {
            return null;
        }

        // Avoid a duplicate row when Quartz re-runs a job after a crash
        if (isRecovery && await _repository.HasUnfinishedAsync(scheduledJobId, ct))
            return null;

        var batchJob = new BatchJob
        {
            ScheduledJobId = scheduled.Id,
            JobName = scheduled.Name,
            JobType = scheduled.JobType.ToString(),
            UserId = scheduled.UserId,
            Status = JobExecutionStatus.Draft,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(batchJob, ct);
        return batchJob.Id;
    }
}