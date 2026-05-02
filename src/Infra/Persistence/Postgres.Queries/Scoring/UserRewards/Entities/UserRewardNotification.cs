namespace Suspect.TaskPro.Infra.Persistence.Postgres.Queries.Scoring.UserRewards.Entities;

using Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Enums;

public class UserRewardNotification
{
    public long Id { get; set; }
    public Guid BusinessKey { get; set; }
    public string UserId { get; set; } = string.Empty;
    public UserRewardType RewardType { get; set; }
    public int Points { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReadAt { get; set; }
    public Guid RelatedTransactionBusinessKey { get; set; }
}
