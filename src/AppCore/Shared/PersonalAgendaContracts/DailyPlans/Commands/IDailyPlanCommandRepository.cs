namespace Suspect.TaskPro.AppCore.Shared.Tasks.DailyPlans.Commands;

using OysterFx.AppCore.Domain.ValueObjects;
using OysterFx.AppCore.Shared.Commands;
using Suspect.TaskPro.AppCore.Domain.PersonalAgendaAggregate.Entities;

public interface IDailyPlanCommandRepository : ICommandRepository<DailyPlan, long>
{
    Task<DailyPlan?> GetByPlanDateAsync(DateTime planDate);
    Task<bool> DeleteGraphByBusinessKeyAsync(BusinessKey businessKey);
}
