using JobFlow.Application.DTOs;
using JobFlow.Core.Models;

namespace JobFlow.Application.Interfaces.IService;

public interface IScheduledJobService
{
    Task<IReadOnlyList<ScheduledJob>> GetAllAsync(string userId, CancellationToken ct);
    Task<ScheduledJob?> GetByIdAsync(int id, string userId, CancellationToken ct);
    Task<ScheduledJob> CreateAsync(CreateScheduleJobRequest request, string userId, CancellationToken ct);
    Task<ScheduledJob?> UpdateAsync(int id, UpdateScheduleJobRequest request, string userId, CancellationToken ct);
    Task<ScheduledJob?> SetActiveAsync(int id, bool isActive, string userId, CancellationToken ct);
    Task DeleteAsync(int id, string userId, CancellationToken ct);
}