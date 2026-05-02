namespace Suspect.TaskPro.AppCore.Shared.ScoringContracts.UserRewards.Commands.GrantUserReward;

using OysterFx.AppCore.Shared.Commands;
using Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Enums;

public class GrantUserRewardCommand : ICommand<Guid>
{
    public string UserId { get; set; } = string.Empty;
    public UserRewardType RewardType { get; set; }
    public int Points { get; set; }
    public string ReferenceKey { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? NotificationTitle { get; set; }
    public string? NotificationMessage { get; set; }
    public DateTime? OccurredAt { get; set; }
    public bool CreateNotification { get; set; } = true;
    public bool UpdateIfExists { get; set; }
}
