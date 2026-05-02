namespace Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.DailyPlans.Commands.EditDailyPlanItem;

using OysterFx.AppCore.Shared.Commands;

public class EditDailyPlanItemCommand : ICommand<bool>
{
    /// <summary>
    /// Daily plan business key.
    /// </summary>
    /// <example>0f4c2e0b-9ac3-4dcb-bd22-4fe7fe0f3b10</example>
    public Guid DailyPlanBusinessKey { get; set; }

    /// <summary>
    /// Daily plan item business key.
    /// </summary>
    /// <example>b11be0db-4f45-4dd2-a95b-5c1a6ef35d0b</example>
    public Guid DailyPlanItemBusinessKey { get; set; }

    /// <summary>
    /// Updated item title.
    /// </summary>
    /// <example>30 minutes walking</example>
    public string ItemTitle { get; set; } = string.Empty;
}
