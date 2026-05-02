namespace Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Queries;

using OysterFx.AppCore.Shared.Queries;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Queries.GetAllDailyScores;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Queries.GetDailyScoreByDate;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Queries.GetLatestDailyScore;

public interface IDailyScoreQueryRepository : IQueryRepository
{
    Task<GetDailyScoreByDateQueryResult?> QueryAsync(GetDailyScoreByDateQuery query);
    Task<List<GetAllDailyScoresQueryResult?>> QueryAsync(GetAllDailyScoresQuery query);
    Task<GetLatestDailyScoreQueryResult?> QueryAsync(GetLatestDailyScoreQuery query);
}


