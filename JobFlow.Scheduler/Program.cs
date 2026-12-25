using JobFlow.Application;
using JobFlow.Infrastructure;
using JobFlow.Scheduler.Quartz;
using JobFlow.Scheduler.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Quartz;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddJobFlowScheduling(builder.Configuration);
builder.Services.AddApplication();

builder.Services.AddQuartzHostedService(options => options.WaitForJobsToComplete = true );

builder.Services.AddHostedService<ScheduledJobDispatcher>();

var host = builder.Build();

await host.RunAsync();