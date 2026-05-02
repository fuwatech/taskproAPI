namespace Suspect.TaskPro.AppCore.Shared.ScoringContracts.UserRewards.Commands;

using OysterFx.AppCore.Shared.Commands;
using Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Entities;

public interface IUserRewardNotificationCommandRepository : ICommandRepository<UserRewardNotification, long>
{
    Task<UserRewardNotification?> GetByRelatedTransactionBusinessKeyAsync(Guid relatedTransactionBusinessKey);
}
