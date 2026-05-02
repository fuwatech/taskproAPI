namespace Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.DailyPlans.Commands.RemoveDailyPlanItem;

using OysterFx.AppCore.Shared.Commands;

public class RemoveDailyPlanItemCommand : ICommand<bool>
{
    public Guid DailyPlanBusinessKey { get; set; }
    public Guid DailyPlanItemBusinessKey { get; set; }
}

