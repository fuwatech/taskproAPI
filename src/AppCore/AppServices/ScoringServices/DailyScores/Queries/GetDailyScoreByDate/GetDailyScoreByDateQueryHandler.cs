namespace Suspect.TaskPro.AppCore.AppServices.ScoringServices.DailyScores.Queries.GetDailyScoreByDate;

using OysterFx.AppCore.AppServices.Queries;
using OysterFx.AppCore.Shared.Queries.Common;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Queries;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Queries.GetDailyScoreByDate;

public class GetDailyScoreByDateQueryHandler : QueryHandler<GetDailyScoreByDateQuery, GetDailyScoreByDateQueryResult?>
{
    private readonly IDailyScoreQueryRepository _dailyScoreQueryRepository;

    public GetDailyScoreByDateQueryHandler(IDailyScoreQueryRepository dailyScoreQueryRepository)
    {
        _dailyScoreQueryRepository = dailyScoreQueryRepository;
    }

    public override async Task<QueryResult<GetDailyScoreByDateQueryResult?>> ExecuteAsync(GetDailyScoreByDateQuery request)
    {
        var queryResult = await _dailyScoreQueryRepository.QueryAsync(request);
        return await AsQueryResult(queryResult);
    }
}


