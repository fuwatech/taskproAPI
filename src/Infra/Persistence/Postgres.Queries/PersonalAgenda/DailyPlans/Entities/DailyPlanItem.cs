namespace Suspect.TaskPro.Infra.Persistence.Postgres.Queries.PersonalAgenda.DailyPlans.Entities;

public class DailyPlanItem
{
    public long Id { get; set; }
    public Guid BusinessKey { get; set; }
    public Guid DailyPlanBusinessKey { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsDone { get; set; }
    public int Order { get; set; }
}

