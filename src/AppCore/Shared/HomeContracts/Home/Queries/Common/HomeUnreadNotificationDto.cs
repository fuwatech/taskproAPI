namespace Suspect.TaskPro.AppCore.Shared.HomeContracts.Home.Queries.Common;

using Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Enums;

public class HomeUnreadNotificationDto
{
    public Guid BusinessKey { get; set; }
    public UserRewardType RewardType { get; set; }
    public int Points { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
