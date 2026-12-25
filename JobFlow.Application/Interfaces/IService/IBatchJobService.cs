namespace JobFlow.Application.Interfaces.IService;

public interface IBatchJobService
{
    Task<int?> CreateFromScheduleAsync(int scheduledJobId, bool isRecovery, CancellationToken ct);
}