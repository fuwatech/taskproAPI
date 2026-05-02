namespace Suspect.TaskPro.Infra.Persistence.Postgres.Queries.Scoring.DailyScores;

using OysterFx.Infra.Persistence.RDB.Queries;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Queries;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Queries.Common;
using Suspect.TaskPro.AppCore.Shared.TaskContracts.WorkItems.Queries;

public class DailyScheduleMetricsQueryRepository : QueryRepository<AppQueryDbContext>, IDailyScheduleMetricsQueryRepository
{
    private readonly IAdminWorkItemScheduleQueryRepository _adminWorkItemScheduleQueryRepository;

    public DailyScheduleMetricsQueryRepository(
        AppQueryDbContext dbContext,
        IAdminWorkItemScheduleQueryRepository adminWorkItemScheduleQueryRepository) : base(dbContext)
    {
        _adminWorkItemScheduleQueryRepository = adminWorkItemScheduleQueryRepository;
    }

    public async Task<DailyScheduleMetricsDto> GetMetricsAsync(DateTime scoreDate, string userId)
    {
        var workItems = await _adminWorkItemScheduleQueryRepository
            .GetUserDailySchedulesAsync(userId, scoreDate.Date);

        var scheduledWorkItems = workItems.Where(x => x.HasScheduleForDay);
        var totalSchedules = scheduledWorkItems.Sum(x => x.TotalSchedulesForDay);
        var completedSchedules = scheduledWorkItems.Sum(x => x.CompletedSchedulesForDay);

        return new DailyScheduleMetricsDto
        {
            TotalSchedules = totalSchedules,
            CompletedSchedules = completedSchedules,
        };
    }
}


