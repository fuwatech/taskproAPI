
using Supect.TaskPro.Infra.BackgroundJobs.Abstractions;
using Supect.TaskPro.Infra.InternalServices.UserApiCaller.Abstractions;
using Supect.TaskPro.Infra.InternalServices.UserApiCaller.ServiceCallers;
using OysterFx.AppCore.Shared.DependencyInjections;


namespace Supect.TaskPro.Infra.BackgroundJobs.HangfireService.Services;

public class UserBatchDispatcherJob : IUserBatchDispatcherJob, ITransientLifetimeMarker
{
   
    private readonly IUserService _userService;
    private readonly IJobScheduler _scheduler;

    public UserBatchDispatcherJob(
        IUserService userService,
        IJobScheduler scheduler)
    {
        _userService = userService;
        _scheduler = scheduler;
    }

    public async Task Execute()
    {
        const int batchSize = 5000;
        int page = 0;

        while (true)
        {
            var rsp = await _userService.GetUsersBatchIDs(new()
            {
                page = page
            });

            if (rsp == null || rsp.UserIds == null || !rsp.UserIds.Any())
                break;

            _scheduler.Enqueue<IProcessUserRewardJob>(
               x => x.Execute(rsp.UserIds));
            if (rsp.UserIds.Count < batchSize)
                break;

            page++;
        }
    }
}

