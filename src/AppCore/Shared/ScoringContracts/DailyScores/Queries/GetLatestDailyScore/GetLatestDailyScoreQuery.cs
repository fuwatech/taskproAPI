namespace Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Queries.GetLatestDailyScore;

using OysterFx.AppCore.Shared.Queries;

public class GetLatestDailyScoreQuery : IQuery<GetLatestDailyScoreQueryResult?>
{
    public static GetLatestDailyScoreQuery CreateInstance() => new();
}
