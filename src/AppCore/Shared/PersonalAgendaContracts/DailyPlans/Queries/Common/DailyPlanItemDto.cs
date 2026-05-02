namespace Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.DailyPlans.Queries.Common;

public class DailyPlanItemDto
{
    public long Id { get; set; }
    public Guid BusinessKey { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsDone { get; set; }
    public int Order { get; set; }
}

