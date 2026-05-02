namespace Suspect.TaskPro.AppCore.Shared.Tasks.DailyPlans.Queries;

using OysterFx.AppCore.Shared.Queries;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.DailyPlans.Queries.GetDailyPlanByDate;

public interface IDailyPlanQueryRepository : IQueryRepository
{
    Task<GetDailyPlanByDateQueryResult?> QueryAsync(GetDailyPlanByDateQuery query);
}

