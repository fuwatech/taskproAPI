
namespace Supect.TaskPro.Infra.BackgroundJobs.HangfireService.Services;

using OysterFx.AppCore.Shared.DependencyInjections;
using Supect.TaskPro.Infra.BackgroundJobs.Abstractions;
using System.Linq.Expressions;
using Hangfire;
public class HangfireJobScheduler : IJobScheduler, ITransientLifetimeMarker
{
    public string Enqueue<T>(Expression<Func<T, Task>> method)
    {
        
        return global::Hangfire.BackgroundJob.Enqueue(method);
    }

    public void Schedule<T>(Expression<Func<T, Task>> method, TimeSpan delay)
    {
        global::Hangfire.BackgroundJob.Schedule(method, delay);
    }

    public void Recurring<T>(string jobId, Expression<Func<T, Task>> method, string cron, TimeZoneInfo? timeZone = null)
    {
         global::Hangfire.RecurringJob.AddOrUpdate(jobId, method, cron, timeZone ?? TimeZoneInfo.Utc);
    }
}
