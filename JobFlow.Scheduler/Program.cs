using JobFlow.Scheduler.Jobs;
using Microsoft.Extensions.Hosting;
using Quartz;

var builder = Host.CreateApplicationBuilder(args);

// Register Quartz scheduler
builder.Services.AddQuartz(q =>
{
    q.ConfigureScheduler(options => options.InstanceName = "JobFlow.Schedular");
    q.UseDefaultThreadPool(maxConcurrency: 1);
    q.ScheduleJob<HelloJob>(trigger => trigger
        .WithIdentity("helloJobTrigger")
        .StartNow()
        .WithSimpleSchedule(x => x
            .WithInterval(TimeSpan.FromSeconds(1))
            .RepeatForever()));
});


// Register Quartz hosted service
builder.Services.AddQuartzHostedService(options => options.WaitForJobsToComplete = true );

var host = builder.Build();

await host.RunAsync();