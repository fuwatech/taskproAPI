namespace Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Commands.CalculateDailyScore;

using OysterFx.AppCore.Shared.Commands;

public class CalculateDailyScoreCommand : ICommand<Guid>
{
    public DateTime ScoreDate { get; set; }
    public string UserId { get; set; } = string.Empty;
}


