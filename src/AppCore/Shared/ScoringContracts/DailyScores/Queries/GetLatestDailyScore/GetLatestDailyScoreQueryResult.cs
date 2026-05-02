namespace Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Queries.GetLatestDailyScore;

public class GetLatestDailyScoreQueryResult
{
    public long Id { get; set; }
    public Guid BusinessKey { get; set; }
    public string UserId { get; set; } = string.Empty;
    public DateTime ScoreDate { get; set; }
    public int TotalSchedules { get; set; }
    public int CompletedSchedules { get; set; }
    public decimal CompletionPercent { get; set; }
    public decimal FinalPercent { get; set; }
    public int BaseScore { get; set; }
    public int BonusScore { get; set; }
    public int PenaltyScore { get; set; }
    public int FinalScore { get; set; }
    public bool IsCalculated { get; set; }
    public DateTime? CalculatedAt { get; set; }
}
