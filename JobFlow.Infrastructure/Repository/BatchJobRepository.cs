using JobFlow.Application.Interfaces.IRepository;
using JobFlow.Core.Enums;
using JobFlow.Core.Models;
using JobFlow.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;

namespace JobFlow.Infrastructure.Repository;

public class BatchJobRepository : IBatchJobRepository
{
    private readonly ApplicationDbContext _dbContext;

    public BatchJobRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<ScheduledJob?> GetScheduledJobAsync(
        int scheduledJobId,
        CancellationToken ct)
    {
        return _dbContext.ScheduledJobs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == scheduledJobId, ct);
    }

    public Task<bool> HasUnfinishedAsync(
        int scheduledJobId,
        CancellationToken ct)
    {
        return _dbContext.BatchJobs
            .AnyAsync(x =>
                    x.ScheduledJobId == scheduledJobId &&
                    (x.Status == JobExecutionStatus.Draft ||
                     x.Status == JobExecutionStatus.Running),
                ct);
    }

    public async Task AddAsync(BatchJob batchJob, CancellationToken ct)
    {
        _dbContext.BatchJobs.Add(batchJob);
        await _dbContext.SaveChangesAsync(ct);
    }
}