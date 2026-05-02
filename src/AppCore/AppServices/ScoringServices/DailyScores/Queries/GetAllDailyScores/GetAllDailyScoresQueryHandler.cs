namespace Suspect.TaskPro.AppCore.AppServices.ScoringServices.DailyScores.Queries.GetAllDailyScores;

using OysterFx.AppCore.AppServices.Queries;
using OysterFx.AppCore.Shared.Queries.Common;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Queries;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Queries.GetAllDailyScores;

public class GetAllDailyScoresQueryHandler : QueryHandler<GetAllDailyScoresQuery, List<GetAllDailyScoresQueryResult?>>
{
    private readonly IDailyScoreQueryRepository _dailyScoreQueryRepository;

    public GetAllDailyScoresQueryHandler(IDailyScoreQueryRepository dailyScoreQueryRepository)
    {
        _dailyScoreQueryRepository = dailyScoreQueryRepository;
    }

    public override async Task<QueryResult<List<GetAllDailyScoresQueryResult?>>> ExecuteAsync(GetAllDailyScoresQuery request)
    {
        var queryResult = await _dailyScoreQueryRepository.QueryAsync(request);
        return await AsQueryResult(queryResult);
    }
}


