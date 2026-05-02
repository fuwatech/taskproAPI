namespace Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.DomainServices;

public interface IDailyScoreCalculator
{
    DailyScoreCalculationResult Calculate(int totalSchedules, int completedSchedules);
}


