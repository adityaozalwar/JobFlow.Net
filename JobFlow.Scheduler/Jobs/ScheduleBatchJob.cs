using Microsoft.Extensions.Logging;
using Quartz;

namespace JobFlow.Scheduler.Jobs;

public class ScheduleBatchJob : IJob
{
    private readonly ILogger<ScheduleBatchJob> _logger;

    public ScheduleBatchJob(ILogger<ScheduleBatchJob> logger)
    {
        _logger = logger;
    }

    public async ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken = default)
    {
        var dataMap = context.JobDetail.JobDataMap;

        var jobName = dataMap.GetString("job_name");
        var jobType = dataMap.GetString("job_type");

        var currentTime = DateTime.Now;

        _logger.LogInformation("==================================");
        _logger.LogInformation("Schedule Batch Job Executed | Job Name: {JobName} | Current Time: {CurrentTime:yyyy-MM-dd HH:mm:ss.fff}", jobName, currentTime);        _logger.LogInformation("==================================");

        await Task.CompletedTask;
    }
}