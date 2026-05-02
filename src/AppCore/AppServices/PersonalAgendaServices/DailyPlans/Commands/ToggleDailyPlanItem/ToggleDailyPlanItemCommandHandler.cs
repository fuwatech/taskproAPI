namespace Suspect.TaskPro.AppCore.AppServices.PersonalAgendaServices.DailyPlans.Commands.ToggleDailyPlanItem;

using OysterFx.AppCore.AppServices.Commands;
using OysterFx.AppCore.Shared.Commands.Common;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.DailyPlans.Commands.ToggleDailyPlanItem;
using Suspect.TaskPro.AppCore.Shared.Tasks.DailyPlans.Commands;

public class ToggleDailyPlanItemCommandHandler : CommandHandler<ToggleDailyPlanItemCommand, bool>
{
    private readonly IDailyPlanCommandRepository _dailyPlanCommandRepository;

    public ToggleDailyPlanItemCommandHandler(IDailyPlanCommandRepository dailyPlanCommandRepository)
    {
        _dailyPlanCommandRepository = dailyPlanCommandRepository;
    }

    public override async Task<CommandResult<bool>> Handle(ToggleDailyPlanItemCommand command)
    {
        var dailyPlan = await _dailyPlanCommandRepository.GetGraphAsync(command.DailyPlanBusinessKey);
        dailyPlan.TogglePlanItem(command.DailyPlanItemBusinessKey);
        await _dailyPlanCommandRepository.CommitAsync();
        return await OkAsync(true);
    }
}

