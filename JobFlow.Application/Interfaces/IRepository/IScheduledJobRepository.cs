using JobFlow.Core.Models;

namespace JobFlow.Application.Interfaces.IRepository;

public interface IScheduledJobRepository
{
    Task<List<ScheduledJob>> GetAllActiveScheduledJobsAsync();
    Task<IReadOnlyList<ScheduledJob>> GetAllScheduledJobsByUserAsync(string userId, CancellationToken ct);
    Task<ScheduledJob?> GetByIdAsync(int id, string userId, CancellationToken ct);
    Task AddOrUpdateAsync(ScheduledJob job, CancellationToken ct);
    Task RemoveAsync( ScheduledJob job, CancellationToken ct);
}