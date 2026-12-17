using Quartz;

namespace JobFlow.Scheduler.Jobs;

[DisallowConcurrentExecution]
public class HelloJob : IJob
{
    public async ValueTask Execute( IJobExecutionContext context, CancellationToken cancellationToken)
    {
        var jobId = Guid.NewGuid();

        Console.WriteLine($"START: {jobId} | {DateTime.Now:HH:mm:ss.fff}");

        await Task.Delay(10000, cancellationToken);

        Console.WriteLine($"END: {jobId} | {DateTime.Now:HH:mm:ss.fff}");
    }
}