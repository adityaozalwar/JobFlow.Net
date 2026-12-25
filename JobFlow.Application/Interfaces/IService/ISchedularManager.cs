using JobFlow.Core.Models;

namespace JobFlow.Application.Interfaces.IService;

public interface IScheduleManager
{
    public Task AddOrUpdateAsync(ScheduledJob job, CancellationToken ct = default);   // For API
    public Task RemoveAsync(ScheduledJob job, CancellationToken ct = default);        // For API
    Task SyncAsync(ScheduledJob job, CancellationToken ct = default); 
    public Task AddIfMissingAsync(ScheduledJob job, CancellationToken ct = default);  // For Schedular
    bool IsValidCron(string expression);
}