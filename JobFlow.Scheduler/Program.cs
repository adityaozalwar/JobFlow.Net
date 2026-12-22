using JobFlow.Infrastructure;
using JobFlow.Scheduler.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Quartz;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);

// Register Quartz scheduler
builder.Services.AddQuartz(q =>
{
    q.ConfigureScheduler(options => options.InstanceName = "JobFlow.Schedular");
    q.UseDefaultThreadPool(maxConcurrency: 1);
});

// Register Quartz hosted service
builder.Services.AddQuartzHostedService(options => options.WaitForJobsToComplete = true );

builder.Services.AddHostedService<ScheduledJobDispatcher>();

var host = builder.Build();

await host.RunAsync();