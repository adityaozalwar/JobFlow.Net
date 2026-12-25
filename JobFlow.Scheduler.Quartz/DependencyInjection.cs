using JobFlow.Application.Interfaces.IService;
using JobFlow.Application.Services;
using JobFlow.Core.Models;
using JobFlow.Scheduler.Quartz.Interfaces;
using JobFlow.Scheduler.Quartz.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace JobFlow.Scheduler.Quartz;

public static class DependencyInjection
{
    public static IServiceCollection AddJobFlowScheduling(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddQuartz(q =>
        {
            q.ConfigureScheduler(options => options.InstanceName = "JobFlow.Schedular");
            q.UseDefaultThreadPool(maxConcurrency: 1);
            q.UsePersistentStore(store =>
            {
                store.UsePostgres(configuration.GetConnectionString("DefaultConnection")!);
                store.UseSystemTextJsonSerializer();

                store.ConfigureStore(options =>
                {
                    options.TablePrefix = "QRTZ_";
                    options.StoreJobDataAsStrings = true;
                });

                store.ProvisionSchema();
            });
        });

        services.AddSingleton<IScheduleManager, ScheduleManager>();
        return services;
    }
}