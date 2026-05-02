namespace Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.DailyPlans.Commands.ToggleDailyPlanItem;

using OysterFx.AppCore.Shared.Commands;

public class ToggleDailyPlanItemCommand : ICommand<bool>
{
    public Guid DailyPlanBusinessKey { get; set; }
    public Guid DailyPlanItemBusinessKey { get; set; }
}

