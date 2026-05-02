namespace Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Queries.GetDailyScoreByDate;

using OysterFx.AppCore.Shared.Queries;

public class GetDailyScoreByDateQuery : IQuery<GetDailyScoreByDateQueryResult?>
{
    public DateTime ScoreDate { get; set; }

    public static GetDailyScoreByDateQuery CreateInstance(DateTime scoreDate)
        => new() { ScoreDate = scoreDate };
}


