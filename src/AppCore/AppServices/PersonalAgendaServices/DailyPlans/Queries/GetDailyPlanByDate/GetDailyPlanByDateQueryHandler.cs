namespace Suspect.TaskPro.AppCore.AppServices.PersonalAgendaServices.DailyPlans.Queries.GetDailyPlanByDate;

using OysterFx.AppCore.AppServices.Queries;
using OysterFx.AppCore.Shared.Queries.Common;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.DailyPlans.Queries.GetDailyPlanByDate;
using Suspect.TaskPro.AppCore.Shared.Tasks.DailyPlans.Queries;

public class GetDailyPlanByDateQueryHandler : QueryHandler<GetDailyPlanByDateQuery, GetDailyPlanByDateQueryResult?>
{
    private readonly IDailyPlanQueryRepository _dailyPlanQueryRepository;

    public GetDailyPlanByDateQueryHandler(IDailyPlanQueryRepository dailyPlanQueryRepository)
    {
        _dailyPlanQueryRepository = dailyPlanQueryRepository;
    }

    public override async Task<QueryResult<GetDailyPlanByDateQueryResult?>> ExecuteAsync(GetDailyPlanByDateQuery request)
    {
        var queryResult = await _dailyPlanQueryRepository.QueryAsync(request);
        return await AsQueryResult(queryResult);
    }
}

