namespace Suspect.TaskPro.Infra.Persistence.Postgres.Queries.Admin;

using Microsoft.EntityFrameworkCore;
using OysterFx.Infra.Auth.UserServices;
using OysterFx.Infra.Persistence.RDB.Queries;

using Supect.TaskPro.Infra.InternalServices.UserApiCaller.Abstractions;
using Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models.Queries.SearchUsers;
using Suspect.TaskPro.AppCore.Shared.AdminContracts.Users.Queries;
using Suspect.TaskPro.AppCore.Shared.AdminContracts.Users.Queries.Common;
using Suspect.TaskPro.AppCore.Shared.AdminContracts.Users.Queries.SearchAdminUsersByPerformance;

public class AdminUserPerformanceQueryRepository : QueryRepository<AppQueryDbContext>, IAdminUserPerformanceQueryRepository
{
    private readonly IUserService _userInfoService;

    public AdminUserPerformanceQueryRepository(AppQueryDbContext dbContext, IUserService userInfoService) : base(dbContext)
    {
        _userInfoService = userInfoService;
    }

    public async Task<List<SearchAdminUsersByPerformanceQueryResult?>> QueryAsync(SearchAdminUsersByPerformanceQuery query)
    {
        var usersResponse = await _userInfoService.SearchUsers(new SearchUsersRequest
        {
            UserId = query.UserId,
            MobileNumber = query.MobileNumber,
            Page = query.Page,
            PageSize = query.PageSize
        });

        if (!usersResponse.IsSuccess || usersResponse.Users.Count == 0)
            return [];

        var userIds = usersResponse.Users
            .Select(x => x.UserId)
            .Distinct()
            .ToList();

        var dailyScores = _dbContext.DailyScores
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => userIds.Contains(x.UserId));

        if (query.DateFrom.HasValue)
            dailyScores = dailyScores.Where(x => x.ScoreDate >= query.DateFrom.Value.Date);

        if (query.DateTo.HasValue)
            dailyScores = dailyScores.Where(x => x.ScoreDate <= query.DateTo.Value.Date);

        if (query.MinCompletionPercent.HasValue)
            dailyScores = dailyScores.Where(x => x.CompletionPercent >= query.MinCompletionPercent.Value);

        if (query.MaxCompletionPercent.HasValue)
            dailyScores = dailyScores.Where(x => x.CompletionPercent <= query.MaxCompletionPercent.Value);

        var matchedScores = await dailyScores
            .OrderByDescending(x => x.ScoreDate)
            .Select(x => new
            {
                UserId = x.UserId,
                Score = new AdminUserDailyScoreDto
                {
                    ScoreDate = x.ScoreDate,
                    TotalSchedules = x.TotalSchedules,
                    CompletedSchedules = x.CompletedSchedules,
                    CompletionPercent = x.CompletionPercent,
                    FinalScore = x.FinalScore,
                    IsCalculated = x.IsCalculated,
                    CalculatedAt = x.CalculatedAt,
                }
            })
            .ToListAsync();

        var scoresByUserId = matchedScores
            .GroupBy(x => x.UserId)
            .ToDictionary(x => x.Key, x => x.Select(y => y.Score).ToList());

        return usersResponse.Users
            .Where(x => scoresByUserId.ContainsKey(x.UserId))
            .Select(x =>
            {
                var matchedDays = scoresByUserId[x.UserId];
                return (SearchAdminUsersByPerformanceQueryResult?)new SearchAdminUsersByPerformanceQueryResult
                {
                    UserId = x.UserId,
                    MobileNumber = x.MobileNumber,
                    MatchedDaysCount = matchedDays.Count,
                    AverageCompletionPercent = matchedDays.Count == 0
                        ? null
                        : Math.Round(matchedDays.Average(y => y.CompletionPercent), 2),
                    MatchedDays = matchedDays
                };
            })
            .ToList();
    }
}
