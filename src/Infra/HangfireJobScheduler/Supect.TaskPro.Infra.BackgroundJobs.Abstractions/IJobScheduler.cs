
using System.Linq.Expressions;

namespace Supect.TaskPro.Infra.BackgroundJobs.Abstractions;
 
public interface IJobScheduler
{
    string Enqueue<T>(Expression<Func<T, Task>> method);

    void Schedule<T>(Expression<Func<T, Task>> method, TimeSpan delay);

    void Recurring<T>(string jobId, Expression<Func<T, Task>> method, string cron, TimeZoneInfo? timeZone = null);
}