namespace Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.DailyPlans.Queries.GetDailyPlanByDate;

using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.DailyPlans.Queries.Common;

public class GetDailyPlanByDateQueryResult
{
    public long Id { get; set; }
    public Guid BusinessKey { get; set; }
    public string? Title { get; set; }
    public DateTime PlanDate { get; set; }
    public List<DailyPlanItemDto> Items { get; set; } = new();
}

