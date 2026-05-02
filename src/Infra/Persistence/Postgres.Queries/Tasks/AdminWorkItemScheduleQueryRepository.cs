namespace Suspect.TaskPro.Infra.Persistence.Postgres.Queries.Tasks;

using Microsoft.EntityFrameworkCore;
using OysterFx.Infra.Persistence.RDB.Queries;
using Suspect.TaskPro.AppCore.Shared.TaskContracts.WorkItems.Queries;
using Suspect.TaskPro.AppCore.Shared.TaskContracts.WorkItems.Queries.Common;

public class AdminWorkItemScheduleQueryRepository : QueryRepository<AppQueryDbContext>, IAdminWorkItemScheduleQueryRepository
{
    public AdminWorkItemScheduleQueryRepository(AppQueryDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<List<AdminDailyWorkItemDto>> GetUserDailySchedulesAsync(string userId, DateTime scheduledDate)
    {
        var normalizedDate = scheduledDate.Date;

        var workItems = _dbContext.WorkItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CreatedByUserId == userId);

        var schedules = _dbContext.WorkItemSchedule
            .AsNoTracking()
            .Where(x => x.ScheduledDate.Date == normalizedDate);
        return await (from workItem in workItems
                      join schedule in schedules
                          on workItem.BusinessKey equals schedule.WorkItemBusinessKey into dailySchedules
                      select new AdminDailyWorkItemDto
                      {
                          Id = workItem.Id,
                          BusinessKey = workItem.BusinessKey,
                          UserId = workItem.CreatedByUserId,
                          Title = workItem.Title,
                          Weight = workItem.Weight,
                          Status = (int)workItem.Status,
                          HasScheduleForDay = dailySchedules.Any(),
                          TotalSchedulesForDay = dailySchedules.Count(),
                          CompletedSchedulesForDay = dailySchedules.Count(x => x.IsDone)
                      }).ToListAsync();
    }
}
