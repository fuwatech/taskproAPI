namespace Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.DailyPlans.Commands.AddDailyPlanItem;

using OysterFx.AppCore.Shared.Commands;

public class AddDailyPlanItemCommand : ICommand<Guid>
{
    /// <summary>
    /// The day the daily note belongs to.
    /// </summary>
    /// <example>2026-03-15T00:00:00Z</example>
    public DateTime PlanDate { get; set; }

    /// <summary>
    /// Optional title for that day.
    /// </summary>
    /// <example>Today's plan</example>
    public string? PlanTitle { get; set; }

    /// <summary>
    /// Daily note item title.
    /// </summary>
    /// <example>20 minutes walking</example>
    public string ItemTitle { get; set; } = string.Empty;
}

