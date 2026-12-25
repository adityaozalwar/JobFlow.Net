using JobFlow.Application.Interfaces.IRepository;
using JobFlow.Application.Interfaces.IService;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Quartz;

namespace JobFlow.Scheduler.Services;

public class ScheduledJobDispatcher : IHostedService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ISchedulerFactory _schedulerFactory;
    private readonly IScheduleManager _scheduleManager;
    private readonly ILogger<ScheduledJobDispatcher> _logger;

    private IScheduler? _scheduler;

    public ScheduledJobDispatcher( IServiceScopeFactory scopeFactory, ISchedulerFactory schedulerFactory, IScheduleManager scheduleManager, ILogger<ScheduledJobDispatcher> logger)
    {
        _scopeFactory = scopeFactory;
        _schedulerFactory = schedulerFactory;
        _scheduleManager = scheduleManager;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken ct)
    {
        _scheduler = await _schedulerFactory.GetScheduler(ct);

        using var scope = _scopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IScheduledJobRepository>();

        foreach (var job in await repository.GetAllActiveScheduledJobsAsync())
        {
            try
            {
                await _scheduleManager.SyncAsync(job, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error scheduling job {JobId}", job.Id);
            }
        }

        await _scheduler.Start(ct);
    }

    public async Task StopAsync(CancellationToken ct)
    {
        if (_scheduler is not null)
        {
            await _scheduler.Shutdown(waitForJobsToComplete: true, cancellationToken: ct);
        }
    }
}