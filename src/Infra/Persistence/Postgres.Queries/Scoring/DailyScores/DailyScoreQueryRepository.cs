namespace Suspect.TaskPro.Infra.Persistence.Postgres.Queries.Scoring.DailyScores;

using Microsoft.EntityFrameworkCore;
using OysterFx.Infra.Persistence.RDB.Queries;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Queries;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Queries.GetAllDailyScores;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Queries.GetDailyScoreByDate;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Queries.GetLatestDailyScore;

public class DailyScoreQueryRepository : QueryRepository<AppQueryDbContext>, IDailyScoreQueryRepository
{
    public DailyScoreQueryRepository(AppQueryDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<GetDailyScoreByDateQueryResult?> QueryAsync(GetDailyScoreByDateQuery query)
    {
        var scoreDate = query.ScoreDate.Date;
        var queryResult = await _dbContext.DailyScores
            .AsNoTracking()
            .Where(x => x.ScoreDate == scoreDate)
            .Select(x => new GetDailyScoreByDateQueryResult
            {
                Id = x.Id,
                BusinessKey = x.BusinessKey,
                ScoreDate = x.ScoreDate,
                TotalSchedules = x.TotalSchedules,
                CompletedSchedules = x.CompletedSchedules,
                CompletionPercent = x.CompletionPercent,
                FinalPercent = x.FinalPercent,
                BaseScore = x.BaseScore,
                BonusScore = x.BonusScore,
                PenaltyScore = x.PenaltyScore,
                FinalScore = x.FinalScore,
                IsCalculated = x.IsCalculated,
                CalculatedAt = x.CalculatedAt,
            })
            .FirstOrDefaultAsync();

        return await Task.FromResult(queryResult);
    }

    public async Task<List<GetAllDailyScoresQueryResult?>> QueryAsync(GetAllDailyScoresQuery query)
    {
        var dailyScores = _dbContext.DailyScores.AsNoTracking().AsQueryable();
        if (query.DateFrom.HasValue)
            dailyScores = dailyScores.Where(x => x.ScoreDate >= query.DateFrom.Value.Date);
        if (query.DateTo.HasValue)
            dailyScores = dailyScores.Where(x => x.ScoreDate <= query.DateTo.Value.Date);

        var queryResult = await dailyScores
            .OrderByDescending(x => x.ScoreDate)
            .Select(x => new GetAllDailyScoresQueryResult
            {
                Id = x.Id,
                BusinessKey = x.BusinessKey,
                ScoreDate = x.ScoreDate,
                TotalSchedules = x.TotalSchedules,
                CompletedSchedules = x.CompletedSchedules,
                CompletionPercent = x.CompletionPercent,
                FinalPercent = x.FinalPercent,
                FinalScore = x.FinalScore,
                IsCalculated = x.IsCalculated,
                CalculatedAt = x.CalculatedAt,
            })
            .ToListAsync();

        return await Task.FromResult(queryResult.Cast<GetAllDailyScoresQueryResult?>().ToList());
    }

    public async Task<GetLatestDailyScoreQueryResult?> QueryAsync(GetLatestDailyScoreQuery query)
    {
        var queryResult = await _dbContext.DailyScores
            .AsNoTracking()
            .OrderByDescending(x => x.ScoreDate)
            .ThenByDescending(x => x.Id)
            .Select(x => new GetLatestDailyScoreQueryResult
            {
                Id = x.Id,
                BusinessKey = x.BusinessKey,
                UserId = x.UserId,
                ScoreDate = x.ScoreDate,
                TotalSchedules = x.TotalSchedules,
                CompletedSchedules = x.CompletedSchedules,
                CompletionPercent = x.CompletionPercent,
                FinalPercent = x.FinalPercent,
                BaseScore = x.BaseScore,
                BonusScore = x.BonusScore,
                PenaltyScore = x.PenaltyScore,
                FinalScore = x.FinalScore,
                IsCalculated = x.IsCalculated,
                CalculatedAt = x.CalculatedAt,
            })
            .FirstOrDefaultAsync();

        return await Task.FromResult(queryResult);
    }
}

