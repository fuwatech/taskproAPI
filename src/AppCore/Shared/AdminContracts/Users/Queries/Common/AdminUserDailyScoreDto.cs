namespace Suspect.TaskPro.AppCore.Shared.AdminContracts.Users.Queries.Common;

public class AdminUserDailyScoreDto
{
    public DateTime ScoreDate { get; set; }
    public int TotalSchedules { get; set; }
    public int CompletedSchedules { get; set; }
    public decimal CompletionPercent { get; set; }
    public decimal FinalPercent { get; set; }
    public int FinalScore { get; set; }
    public bool IsCalculated { get; set; }
    public DateTime? CalculatedAt { get; set; }
}
