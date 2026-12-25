using JobFlow.Application.Interfaces.IRepository;
using JobFlow.Core.Models;
using JobFlow.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;

namespace JobFlow.Infrastructure.Repository;

public class ScheduledJobRepository : IScheduledJobRepository
{
    private readonly ApplicationDbContext _dbContext;

    public ScheduledJobRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<List<ScheduledJob>> GetAllActiveScheduledJobsAsync()
    {
        return await _dbContext.ScheduledJobs
            .AsNoTracking()
            .Where(x => x.IsActive)
            .ToListAsync();    
    }
    
    public async Task<IReadOnlyList<ScheduledJob>> GetAllScheduledJobsByUserAsync(string userId, CancellationToken ct)
    {
        return await _dbContext.ScheduledJobs
            .AsNoTracking()
            .Where(x => x.UserId.ToLower() == userId.ToLower())
            .Include(x => x.BatchJobs
                .OrderByDescending(b => b.CreatedAt)
                .Take(10))
            .ToListAsync(ct);
    }

    public async Task<ScheduledJob?> GetByIdAsync(int id, string userId, CancellationToken ct)
    {
        return await _dbContext.ScheduledJobs
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == id && x.UserId == userId, ct);
    }

    public async Task AddOrUpdateAsync(ScheduledJob job, CancellationToken ct)
    {
        var existingJob = await _dbContext.ScheduledJobs
            .FirstOrDefaultAsync(
                x => x.Id == job.Id && x.UserId == job.UserId,
                ct);

        if (existingJob is null)
        {
            await _dbContext.ScheduledJobs.AddAsync(job, ct);
        }
        else
        {
            _dbContext.Entry(existingJob).CurrentValues.SetValues(job);
        }

        await _dbContext.SaveChangesAsync(ct);
    }

    public async Task RemoveAsync(ScheduledJob job, CancellationToken ct)
    {
        var existingJob = await _dbContext.ScheduledJobs
            .FirstOrDefaultAsync(x => x.Id == job.Id && x.UserId == job.UserId, ct);

        if (existingJob is null)
            return;

        _dbContext.ScheduledJobs.Remove(existingJob);

        await _dbContext.SaveChangesAsync(ct);
    }
}