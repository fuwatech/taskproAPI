namespace Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.DomainServices;

public class DailyScoreCalculationResult
{
    public int TotalSchedules { get; set; }
    public int CompletedSchedules { get; set; }
    public decimal CompletionPercent { get; set; }
    public int BaseScore { get; set; }
    public int BonusScore { get; set; }
    public int PenaltyScore { get; set; }
    public int FinalScore => BaseScore + BonusScore + PenaltyScore;
}


