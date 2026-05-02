namespace Suspect.TaskPro.AppCore.AppServices.PersonalAgendaServices.DailyPlans.Commands.AddDailyPlanItem;

using OysterFx.AppCore.AppServices.Commands;
using OysterFx.AppCore.Shared.Commands.Common;
using Suspect.TaskPro.AppCore.Domain.PersonalAgendaAggregate.Entities;
using Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.DailyPlans.Commands.AddDailyPlanItem;
using Suspect.TaskPro.AppCore.Shared.Tasks.DailyPlans.Commands;

public class AddDailyPlanItemCommandHandler : CommandHandler<AddDailyPlanItemCommand, Guid>
{
    private readonly IDailyPlanCommandRepository _dailyPlanCommandRepository;

    public AddDailyPlanItemCommandHandler(IDailyPlanCommandRepository dailyPlanCommandRepository)
    {
        _dailyPlanCommandRepository = dailyPlanCommandRepository;
    }

    public override async Task<CommandResult<Guid>> Handle(AddDailyPlanItemCommand command)
    {
        var normalizedDate = command.PlanDate.Date;
        var dailyPlan = await _dailyPlanCommandRepository.GetByPlanDateAsync(normalizedDate);

        if (dailyPlan is null)
        {
            dailyPlan = DailyPlan.CreateInstance(command.PlanTitle, normalizedDate);
            await _dailyPlanCommandRepository.InsertAsync(dailyPlan);
        }
        else if (!string.IsNullOrWhiteSpace(command.PlanTitle) && !string.Equals(dailyPlan.Title, command.PlanTitle.Trim(), StringComparison.Ordinal))
        {
            dailyPlan.Rename(command.PlanTitle);
        }

        var item = dailyPlan.AddPlanItem(command.ItemTitle);

        await _dailyPlanCommandRepository.CommitAsync();
        return await OkAsync(item.BusinessKey.Value);
    }
}

