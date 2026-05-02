namespace Suspect.TaskPro.AppCore.AppServices.PersonalAgendaServices.DailyPlans.Commands.EditDailyPlanItem;

using OysterFx.AppCore.AppServices.Commands;
using OysterFx.AppCore.Shared.Commands.Common;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.DailyPlans.Commands.EditDailyPlanItem;
using Suspect.TaskPro.AppCore.Shared.Tasks.DailyPlans.Commands;

public class EditDailyPlanItemCommandHandler : CommandHandler<EditDailyPlanItemCommand, bool>
{
    private readonly IDailyPlanCommandRepository _dailyPlanCommandRepository;

    public EditDailyPlanItemCommandHandler(IDailyPlanCommandRepository dailyPlanCommandRepository)
    {
        _dailyPlanCommandRepository = dailyPlanCommandRepository;
    }

    public override async Task<CommandResult<bool>> Handle(EditDailyPlanItemCommand command)
    {
        var dailyPlan = await _dailyPlanCommandRepository.GetGraphAsync(command.DailyPlanBusinessKey);
        dailyPlan.RenamePlanItem(command.DailyPlanItemBusinessKey, command.ItemTitle);
        await _dailyPlanCommandRepository.CommitAsync();
        return await OkAsync(true);
    }
}
