namespace Suspect.TaskPro.AppCore.AppServices.PersonalAgendaServices.DailyPlans.Commands.RemoveDailyPlanItem;

using OysterFx.AppCore.AppServices.Commands;
using OysterFx.AppCore.Shared.Commands.Common;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.DailyPlans.Commands.RemoveDailyPlanItem;
using Suspect.TaskPro.AppCore.Shared.Tasks.DailyPlans.Commands;

public class RemoveDailyPlanItemCommandHandler : CommandHandler<RemoveDailyPlanItemCommand, bool>
{
    private readonly IDailyPlanCommandRepository _dailyPlanCommandRepository;

    public RemoveDailyPlanItemCommandHandler(IDailyPlanCommandRepository dailyPlanCommandRepository)
    {
        _dailyPlanCommandRepository = dailyPlanCommandRepository;
    }

    public override async Task<CommandResult<bool>> Handle(RemoveDailyPlanItemCommand command)
    {
        var dailyPlan = await _dailyPlanCommandRepository.GetGraphAsync(command.DailyPlanBusinessKey);
        dailyPlan.RemovePlanItem(command.DailyPlanItemBusinessKey);
        await _dailyPlanCommandRepository.CommitAsync();
        return await OkAsync(true);
    }
}

