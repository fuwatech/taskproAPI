using OysterFx.AppCore.Domain.Aggregates;

namespace Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Entities;

public class DailyScore : AggregateRoot
{
    public string UserId { get; private set; } = string.Empty;
    public DateTime ScoreDate { get; private set; }
    public int TotalSchedules { get; private set; }
    public int CompletedSchedules { get; private set; }
    public decimal CompletionPercent { get; private set; }
    public decimal FinalPercent { get; private set; }
    public int BaseScore { get; private set; }
    public int BonusScore { get; private set; }
    public int PenaltyScore { get; private set; }
    public int FinalScore { get; private set; }
    public bool IsCalculated { get; private set; }
    public DateTime? CalculatedAt { get; private set; }

    protected DailyScore() { }

    private DailyScore(string userId, DateTime scoreDate)
    {
        UserId = userId;
        ScoreDate = scoreDate.Date;
    }

    public static DailyScore CreateInstance(string userId, DateTime scoreDate) => new(userId, scoreDate);

    public void ApplyCalculation(
        int totalSchedules,
        int completedSchedules,
        decimal completionPercent,
        int baseScore,
        int bonusScore,
        int penaltyScore,
        DateTime calculatedAt)
    {
        if (totalSchedules < 0)
            throw new InvalidOperationException("Total schedules cannot be negative.");

        if (completedSchedules < 0 || completedSchedules > totalSchedules)
            throw new InvalidOperationException("Completed schedules are out of range.");

        TotalSchedules = totalSchedules;
        CompletedSchedules = completedSchedules;
        CompletionPercent = completionPercent;
        // For now, admin performance percent is the same daily completion percent.
        FinalPercent = completionPercent;
        BaseScore = baseScore;
        BonusScore = bonusScore;
        PenaltyScore = penaltyScore;
        FinalScore = baseScore + bonusScore + penaltyScore;
        IsCalculated = true;
        CalculatedAt = calculatedAt;
    }
}
