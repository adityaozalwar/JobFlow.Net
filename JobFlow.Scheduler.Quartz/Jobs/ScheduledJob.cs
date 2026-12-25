using JobFlow.Application.Interfaces.IService;
using Microsoft.Extensions.Logging;
using Quartz;

namespace JobFlow.Scheduler.Quartz.Jobs;

public class ScheduleBatchJob : IJob
{
    private readonly IBatchJobService _batchJobService;
    private readonly ILogger<ScheduleBatchJob> _logger;

    public ScheduleBatchJob(IBatchJobService batchJobService, ILogger<ScheduleBatchJob> logger)
    {
        _batchJobService = batchJobService;
        _logger = logger;
    }

    public async ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken = default)
    {
        var rawId = context.JobDetail.JobDataMap.GetString("scheduled_job_id");

        if (!int.TryParse(rawId, out var scheduledJobId))
        {
            _logger.LogError("Invalid scheduled_job_id: {RawId}", rawId);
            return;
        }

        try
        {
            var batchJobId = await _batchJobService.CreateFromScheduleAsync( scheduledJobId, context.Recovering, cancellationToken);

            if (batchJobId is not null)
                _logger.LogInformation("Created batch job {BatchJobId} for scheduled job {ScheduledJobId}",
                    batchJobId, scheduledJobId);
        }
        catch (Exception ex)  
        {
            _logger.LogError(ex, "Failed to create batch job for scheduled job {ScheduledJobId}", scheduledJobId);
            throw;
        }
    }
}