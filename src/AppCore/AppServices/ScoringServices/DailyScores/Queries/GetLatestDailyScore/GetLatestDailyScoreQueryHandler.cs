namespace Suspect.TaskPro.AppCore.AppServices.ScoringServices.DailyScores.Queries.GetLatestDailyScore;

using OysterFx.AppCore.AppServices.Queries;
using OysterFx.AppCore.Shared.Queries.Common;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Queries;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Queries.GetLatestDailyScore;

public class GetLatestDailyScoreQueryHandler : QueryHandler<GetLatestDailyScoreQuery, GetLatestDailyScoreQueryResult?>
{
    private readonly IDailyScoreQueryRepository _dailyScoreQueryRepository;

    public GetLatestDailyScoreQueryHandler(IDailyScoreQueryRepository dailyScoreQueryRepository)
    {
        _dailyScoreQueryRepository = dailyScoreQueryRepository;
    }

    public override async Task<QueryResult<GetLatestDailyScoreQueryResult?>> ExecuteAsync(GetLatestDailyScoreQuery request)
    {
        var queryResult = await _dailyScoreQueryRepository.QueryAsync(request);
        return await AsQueryResult(queryResult);
    }
}
