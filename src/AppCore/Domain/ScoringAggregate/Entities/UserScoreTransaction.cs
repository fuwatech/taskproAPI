namespace Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Entities;

using OysterFx.AppCore.Domain.Aggregates;
using Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Enums;

public class UserScoreTransaction : AggregateRoot
{
    public string UserId { get; private set; } = string.Empty;
    public UserRewardType TransactionType { get; private set; }
    public int Points { get; private set; }
    public string ReferenceKey { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public DateTime OccurredAt { get; private set; }

    protected UserScoreTransaction() { }

    private UserScoreTransaction(
        string userId,
        UserRewardType transactionType,
        int points,
        string referenceKey,
        string description,
        DateTime occurredAt)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new InvalidOperationException("User id is required.");

        if (points == 0)
            throw new InvalidOperationException("Points cannot be zero.");

        if (string.IsNullOrWhiteSpace(referenceKey))
            throw new InvalidOperationException("Reference key is required.");

        UserId = userId;
        TransactionType = transactionType;
        Points = points;
        ReferenceKey = referenceKey;
        Description = description;
        OccurredAt = occurredAt;
    }

    public static UserScoreTransaction CreateInstance(
        string userId,
        UserRewardType transactionType,
        int points,
        string referenceKey,
        string description,
        DateTime occurredAt)
        => new(userId, transactionType, points, referenceKey, description, occurredAt);

    public void Update(int points, string description, DateTime occurredAt)
    {
        if (points == 0)
            throw new InvalidOperationException("Points cannot be zero.");

        Points = points;
        Description = description;
        OccurredAt = occurredAt;
    }
}
