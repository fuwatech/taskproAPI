namespace Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Commands;

using OysterFx.AppCore.Shared.Commands;
using Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Entities;

public interface IDailyScoreCommandRepository : ICommandRepository<DailyScore, long>
{
    Task<DailyScore?> GetByScoreDateAsync(DateTime scoreDate, string userId);
}


