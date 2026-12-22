using JobFlow.Core.Models;

namespace JobFlow.Application.Interfaces.IRepository;

public interface IScheduledJobRepository
{
    Task<List<ScheduledJob>> GetAllActiveScheduledJobs();
}