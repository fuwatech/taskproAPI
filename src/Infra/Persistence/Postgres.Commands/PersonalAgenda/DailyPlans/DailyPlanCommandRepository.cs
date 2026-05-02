namespace Suspect.TaskPro.Infra.Persistence.Postgres.Commands.PersonalAgenda.DailyPlans;

using Microsoft.EntityFrameworkCore;
using OysterFx.AppCore.Domain.ValueObjects;
using OysterFx.Infra.Auth.UserServices;
using OysterFx.Infra.Persistence.RDB.Commands;
using Suspect.TaskPro.AppCore.Domain.PersonalAgendaAggregate.Entities;
using Suspect.TaskPro.AppCore.Shared.Tasks.DailyPlans.Commands;

public class DailyPlanCommandRepository : CommandRepository<DailyPlan, AppCommandDbContext>, IDailyPlanCommandRepository
{
    private readonly IUserInfoService _userInfoService;

    public DailyPlanCommandRepository(AppCommandDbContext dbContext, IUserInfoService userInfoService) : base(dbContext)
    {
        _userInfoService = userInfoService;
    }

    public async Task<DailyPlan?> GetByPlanDateAsync(DateTime planDate)
    {
        var normalizedDate = planDate.Date;

        return await _dbContext.DailyPlans
            .Include(x => x.PlanItems)
            .FirstOrDefaultAsync(x =>
                x.PlanDate == normalizedDate &&
                EF.Property<string>(x, "CreatedByUserId") == _userInfoService.UserId);
    }

    public async Task<bool> DeleteGraphByBusinessKeyAsync(BusinessKey businessKey)
    {
        var entity = GetGraph(businessKey);
        if (entity is not null && !entity.Id.Equals(default))
            _dbContext.Set<DailyPlan>().Remove(entity);

        return await Task.FromResult(true);
    }
}

