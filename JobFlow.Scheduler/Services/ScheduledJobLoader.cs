// using JobFlow.Core.Enums;
// using JobFlow.Core.Models;
// using JobFlow.Infrastructure.DbContext;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.DependencyInjection;
// using Microsoft.Extensions.Hosting;
// using Microsoft.Extensions.Logging;
// using Quartz;
//
// namespace JobFlow.Scheduler.Services;
//
// public class ScheduledJobLoader : IHostedService
// {
//     private readonly IServiceScopeFactory _scopeFactory;
//     private readonly ISchedulerFactory _schedulerFactory;
//     private readonly ILogger<ScheduledJobLoader> _logger;
//
//     public ScheduledJobLoader(
//         IServiceScopeFactory scopeFactory,
//         ISchedulerFactory schedulerFactory,
//         ILogger<ScheduledJobLoader> logger)
//     {
//         _scopeFactory = scopeFactory;
//         _schedulerFactory = schedulerFactory;
//         _logger = logger;
//     }
//
//     public async Task StartAsync(CancellationToken cancellationToken)
//     {
//         _logger.LogInformation("Loading scheduled jobs...");
//
//         using var scope = _scopeFactory.CreateScope();
//
//         var dbContext = scope.ServiceProvider
//             .GetRequiredService<ApplicationDbContext>();
//
//         var scheduler = await _schedulerFactory.GetScheduler(
//             cancellationToken);
//
//         var scheduledJobs = await dbContext.ScheduledJobs
//             .AsNoTracking()
//             .Where(x =>
//                 x.TriggerType == TriggerType.Scheduled &&
//                 x.IsActive)
//             .ToListAsync(cancellationToken);
//
//         foreach (var scheduledJob in scheduledJobs)
//         {
//             await RegisterJob(
//                 scheduler,
//                 scheduledJob,
//                 cancellationToken);
//         }
//
//         _logger.LogInformation(
//             "Loaded {Count} scheduled jobs.",
//             scheduledJobs.Count);
//     }
//
//     private async Task RegisterJob(
//         IScheduler scheduler,
//         ScheduledJob scheduledJob,
//         CancellationToken cancellationToken)
//     {
//         if (!scheduledJob.ScheduledAt.HasValue)
//         {
//             _logger.LogWarning(
//                 "Scheduled job {JobId} has no ScheduledAt value.",
//                 scheduledJob.Id);
//
//             return;
//         }
//
//         var jobKey = new JobKey(
//             scheduledJob.Id.ToString(),
//             scheduledJob.UserId);
//
//         // Avoid duplicate registration
//         // if (await scheduler.CheckExists(jobKey, cancellationToken))
//         // {
//         //     _logger.LogInformation(
//         //         "Job {JobId} is already registered.",
//         //         scheduledJob.Id);
//         //
//         //     return;
//         // }
//         //
//         // var jobDetail = JobBuilder.Create<ScheduledJobExecutor>()
//         //     .WithIdentity(jobKey)
//         //     .UsingJobData("ScheduleJobId", scheduledJob.Id.ToString())
//         //     .UsingJobData("UserId", scheduledJob.UserId)
//         //     .Build();
//
//         // var trigger = TriggerBuilder.Create()
//         //     .WithIdentity(
//         //         $"trigger_{scheduledJob.Id}",
//         //         scheduledJob.UserId)
//         //     .ForJob(jobKey)
//         //     .StartAt(scheduledJob.ScheduledAt.Value)
//         //     .WithSimpleSchedule(x => x
//         //         .WithMisfireHandlingInstructionFireNow())
//         //     .Build();
//         //
//         // await scheduler.ScheduleJob(
//         //     jobDetail,
//         //     trigger,
//         //     cancellationToken);
//
//         _logger.LogInformation(
//             "Registered scheduled job {JobId} for user {UserId} at {Time}",
//             scheduledJob.Id,
//             scheduledJob.UserId,
//             scheduledJob.ScheduledAt);
//     }
//
//     public Task StopAsync(CancellationToken cancellationToken)
//     {
//         return Task.CompletedTask;
//     }
// }