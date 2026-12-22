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
    
    public async Task<List<ScheduledJob>> GetAllActiveScheduledJobs()
    {
        return await _dbContext.ScheduledJobs
            .AsNoTracking()
            .Where(x => x.IsActive)
            .ToListAsync();    }
}