using JobFlow.Core.Models;

namespace JobFlow.Application.Interfaces.IRepository;

public interface IBatchJobRepository
{
    Task<ScheduledJob?> GetScheduledJobAsync(int scheduledJobId, CancellationToken ct);
    Task<bool> HasUnfinishedAsync(int scheduledJobId, CancellationToken ct);
    Task AddAsync(BatchJob batchJob, CancellationToken ct);
}