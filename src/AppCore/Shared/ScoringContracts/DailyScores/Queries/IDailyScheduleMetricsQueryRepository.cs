namespace Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Queries;

using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Queries.Common;

public interface IDailyScheduleMetricsQueryRepository
{
    Task<DailyScheduleMetricsDto> GetMetricsAsync(DateTime scoreDate, string userId);
}


