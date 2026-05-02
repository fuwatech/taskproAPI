namespace Suspect.TaskPro.Infra.Persistence.Postgres.Queries.Home;

using Microsoft.EntityFrameworkCore;
using OysterFx.Infra.Auth.UserServices;
using OysterFx.Infra.Persistence.RDB.Queries;
using Supect.TaskPro.Infra.InternalServices.UserApiCaller.Abstractions;
using Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models.Commands;
using Suspect.TaskPro.AppCore.Shared.HomeContracts.Home.Queries;
using Suspect.TaskPro.AppCore.Shared.HomeContracts.Home.Queries.Common;
using Suspect.TaskPro.AppCore.Shared.HomeContracts.Home.Queries.GetHome;
using Suspect.TaskPro.AppCore.Shared.TaskContracts.WorkItems.Queries.Common;
using Suspect.TaskPro.AppCore.Shared.TaskContracts.WorkItems.Queries.GetAllWorkItems;

public class HomeQueryRepository : QueryRepository<AppQueryDbContext>, IHomeQueryRepository
{
    private readonly IUserService _userService;
    private readonly IUserInfoService _userInfoService;

    public HomeQueryRepository(
        AppQueryDbContext dbContext,
        IUserService userService,
        IUserInfoService userInfoService) : base(dbContext)
    {
        _userService = userService;
        _userInfoService = userInfoService;
    }

    public async Task<GetHomeQueryResult?> QueryAsync(GetHomeQuery query)
    {
        var totalScore = await _dbContext.UserScoreTransactions
            .AsNoTracking()
            .Select(x => (int?)x.Points)
            .SumAsync() ?? 0;

        var unreadNotifications = await _dbContext.UserRewardNotifications
            .AsNoTracking()
            .Where(x => !x.IsRead)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new HomeUnreadNotificationDto
            {
                BusinessKey = x.BusinessKey,
                RewardType = x.RewardType,
                Points = x.Points,
                Title = x.Title,
                Message = x.Message,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        var dailyNoteDates = await _dbContext.DailyPlans
            .AsNoTracking()
            .Select(x => x.PlanDate)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync();

        var workItems = await (
            from workItem in _dbContext.WorkItems.AsNoTracking()
            join schedule in _dbContext.WorkItemSchedule.AsNoTracking()
                on workItem.BusinessKey equals schedule.WorkItemBusinessKey into schedules
            select new GetAllWorkItemsQueryResult
            {
                Id = workItem.Id,
                BusinessKey = workItem.BusinessKey,
                RecurrenceType = workItem.RecurrenceType,
                Status = workItem.Status,
                Title = workItem.Title,
                AlarmTime = workItem.AlarmTime,
                HasAlarm = workItem.HasAlarm,
                Schedules = schedules.Select(c => new WorkItemScheduleDto
                {
                    Id = c.Id,
                    BusinessKey = c.BusinessKey,
                    IsDone = c.IsDone,
                    ScheduledDate = c.ScheduledDate,
                    WorkItemBusinessKey = workItem.BusinessKey,
                }).ToList()
            })
            .ToListAsync();

        string? userDisplayName = null;
        var userId = _userInfoService.UserId;
        if (!string.IsNullOrWhiteSpace(userId))
        {
            var userProfile = await _userService.GetUserById(new GetUserByIdRequest
            {
                UserId = userId
            });

            if (userProfile.IsSuccess && !string.IsNullOrWhiteSpace(userProfile.DisplayName))
                userDisplayName = userProfile.DisplayName;
        }

        return new GetHomeQueryResult
        {
            TotalScore = totalScore,
            UserDisplayName = userDisplayName,
            UnreadNotifications = unreadNotifications,
            WorkItems = workItems,
            DailyNoteDates = dailyNoteDates
        };
    }
}
