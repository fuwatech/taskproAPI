namespace Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Entities;

using OysterFx.AppCore.Domain.Aggregates;
using Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Enums;

public class UserRewardNotification : AggregateRoot
{
    public string UserId { get; private set; } = string.Empty;
    public UserRewardType RewardType { get; private set; }
    public int Points { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public bool IsRead { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ReadAt { get; private set; }
    public Guid RelatedTransactionBusinessKey { get; private set; }

    protected UserRewardNotification() { }

    private UserRewardNotification(
        string userId,
        UserRewardType rewardType,
        int points,
        string title,
        string message,
        Guid relatedTransactionBusinessKey,
        DateTime createdAt)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new InvalidOperationException("User id is required.");

        if (string.IsNullOrWhiteSpace(title))
            throw new InvalidOperationException("Notification title is required.");

        if (string.IsNullOrWhiteSpace(message))
            throw new InvalidOperationException("Notification message is required.");

        UserId = userId;
        RewardType = rewardType;
        Points = points;
        Title = title;
        Message = message;
        RelatedTransactionBusinessKey = relatedTransactionBusinessKey;
        CreatedAt = createdAt;
        IsRead = false;
    }

    public static UserRewardNotification CreateInstance(
        string userId,
        UserRewardType rewardType,
        int points,
        string title,
        string message,
        Guid relatedTransactionBusinessKey,
        DateTime createdAt)
        => new(userId, rewardType, points, title, message, relatedTransactionBusinessKey, createdAt);

    public void Update(int points, string title, string message, DateTime createdAt)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new InvalidOperationException("Notification title is required.");

        if (string.IsNullOrWhiteSpace(message))
            throw new InvalidOperationException("Notification message is required.");

        Points = points;
        Title = title;
        Message = message;
        CreatedAt = createdAt;
    }

    public void MarkAsRead(DateTime readAt)
    {
        IsRead = true;
        ReadAt = readAt;
    }
}
