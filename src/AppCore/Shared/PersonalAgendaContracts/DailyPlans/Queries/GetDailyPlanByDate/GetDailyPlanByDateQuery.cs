namespace Suspect.TaskPro.AppCore.Shared.PersonalAgendaContracts.DailyPlans.Queries.GetDailyPlanByDate;

using OysterFx.AppCore.Shared.Queries;

public class GetDailyPlanByDateQuery : IQuery<GetDailyPlanByDateQueryResult?>
{
    public DateTime PlanDate { get; set; }

    public static GetDailyPlanByDateQuery CreateInstance(DateTime planDate)
        => new() { PlanDate = planDate };
}

