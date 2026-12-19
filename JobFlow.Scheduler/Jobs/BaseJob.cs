using Quartz;

namespace JobFlow.Scheduler.Jobs;

public class BaseJob : IJob
{
    public async ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken = new CancellationToken())
    {
        throw new NotImplementedException();
    }
}