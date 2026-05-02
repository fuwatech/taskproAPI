namespace Suspect.TaskPro.Infra.Persistence.Postgres.Commands.Scoring.DailyScores;

using Microsoft.EntityFrameworkCore;
using OysterFx.Infra.Persistence.RDB.Commands;
using Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Entities;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Commands;

public class DailyScoreCommandRepository : CommandRepository<DailyScore, AppCommandDbContext>, IDailyScoreCommandRepository
{
    public DailyScoreCommandRepository(AppCommandDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<DailyScore?> GetByScoreDateAsync(DateTime scoreDate, string userId)
    {
        var normalizedDate = scoreDate.Date;
        return await _dbContext.DailyScores.FirstOrDefaultAsync(x =>
            x.ScoreDate == normalizedDate &&
            x.UserId == userId);
    }
}


