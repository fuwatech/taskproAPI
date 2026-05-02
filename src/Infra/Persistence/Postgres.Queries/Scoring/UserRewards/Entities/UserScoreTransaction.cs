namespace Suspect.TaskPro.Infra.Persistence.Postgres.Queries.Scoring.UserRewards.Entities;

using Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Enums;

public class UserScoreTransaction
{
    public long Id { get; set; }
    public Guid BusinessKey { get; set; }
    public string UserId { get; set; } = string.Empty;
    public UserRewardType TransactionType { get; set; }
    public int Points { get; set; }
    public string ReferenceKey { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime OccurredAt { get; set; }
}
