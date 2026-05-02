namespace Suspect.TaskPro.AppCore.DomainServices.ScoringServices;

using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.DomainServices;

public class DailyScoreCalculator : IDailyScoreCalculator
{
    public DailyScoreCalculationResult Calculate(int totalSchedules, int completedSchedules)
    {
        if (totalSchedules < 0)
            throw new InvalidOperationException("Total schedules cannot be negative.");

        if (completedSchedules < 0 || completedSchedules > totalSchedules)
            throw new InvalidOperationException("Completed schedules are out of range.");

        if (totalSchedules == 0)
        {
            return new DailyScoreCalculationResult
            {
                TotalSchedules = 0,
                CompletedSchedules = 0,
                CompletionPercent = 0,
                BaseScore = 0,
                BonusScore = 0,
                PenaltyScore = 0,
            };
        }

        var completionPercent = Math.Round((decimal)completedSchedules / totalSchedules * 100m, 2, MidpointRounding.AwayFromZero);
        var baseScore = 0;
        var bonusScore = 0;
        var penaltyScore = 0;

        if (completedSchedules == 0)
        {
            penaltyScore = -1;
        }
        else if (completionPercent <= 25m)
        {
            baseScore = 1;
        }
        else if (completionPercent <= 50m)
        {
            baseScore = 2;
        }
        else if (completionPercent <= 75m)
        {
            baseScore = 3;
        }
        else
        {
            baseScore = 4;
        }

        if (completionPercent == 100m)
            bonusScore = 1;

        return new DailyScoreCalculationResult
        {
            TotalSchedules = totalSchedules,
            CompletedSchedules = completedSchedules,
            CompletionPercent = completionPercent,
            BaseScore = baseScore,
            BonusScore = bonusScore,
            PenaltyScore = penaltyScore,
        };
    }
}


