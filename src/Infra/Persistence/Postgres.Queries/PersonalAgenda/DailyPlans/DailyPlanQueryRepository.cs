namespace Suspect.TaskPro.Infra.Persistence.Postgres.Queries.PersonalAgenda.DailyPlans;

using Microsoft.EntityFrameworkCore;
using OysterFx.Infra.Persistence.RDB.Queries;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.DailyPlans.Queries.Common;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.DailyPlans.Queries.GetDailyPlanByDate;
using Suspect.TaskPro.AppCore.Shared.Tasks.DailyPlans.Queries;

public class DailyPlanQueryRepository : QueryRepository<AppQueryDbContext>, IDailyPlanQueryRepository
{
    public DailyPlanQueryRepository(AppQueryDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<GetDailyPlanByDateQueryResult?> QueryAsync(GetDailyPlanByDateQuery query)
    {
        var normalizedDate = query.PlanDate.Date;
        var start = DateTime.SpecifyKind(normalizedDate, DateTimeKind.Utc);
        var end = start.AddDays(1);


        var dailyPlans = _dbContext.DailyPlans.AsNoTracking();
        var dailyPlanItems = _dbContext.DailyPlanItem.AsNoTracking();

        var queryResult = await (from dailyPlan in dailyPlans
                                 join item in dailyPlanItems on dailyPlan.BusinessKey equals item.DailyPlanBusinessKey into items
                                 where dailyPlan.PlanDate >= start && dailyPlan.PlanDate < end
                                 select new GetDailyPlanByDateQueryResult
                                 {
                                     Id = dailyPlan.Id,
                                     BusinessKey = dailyPlan.BusinessKey,
                                     Title = dailyPlan.Title,
                                     PlanDate = dailyPlan.PlanDate,
                                     Items = items
                                         .OrderBy(x => x.Order)
                                         .Select(x => new DailyPlanItemDto
                                         {
                                             Id = x.Id,
                                             BusinessKey = x.BusinessKey,
                                             Title = x.Title,
                                             IsDone = x.IsDone,
                                             Order = x.Order,
                                         }).ToList()
                                 }).FirstOrDefaultAsync();

        return await Task.FromResult(queryResult);
    }
}

