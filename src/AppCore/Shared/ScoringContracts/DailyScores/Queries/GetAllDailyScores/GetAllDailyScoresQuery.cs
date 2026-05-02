namespace Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Queries.GetAllDailyScores;

using OysterFx.AppCore.Shared.Queries;

public class GetAllDailyScoresQuery : IQuery<List<GetAllDailyScoresQueryResult?>>
{
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
}


