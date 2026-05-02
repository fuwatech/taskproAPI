namespace Suspect.TaskPro.Infra.Persistence.Postgres.Queries.PersonalAgenda.DailyPlans.Entities;

public class DailyPlan
{
    public long Id { get; set; }
    public Guid BusinessKey { get; set; }
    public string? Title { get; set; }
    public DateTime PlanDate { get; set; }
    public string? CreatedByUserId { get; set; }
}

