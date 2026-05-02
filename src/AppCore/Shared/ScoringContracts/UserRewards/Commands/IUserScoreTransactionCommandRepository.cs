namespace Suspect.TaskPro.AppCore.Shared.ScoringContracts.UserRewards.Commands;

using OysterFx.AppCore.Shared.Commands;
using Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Entities;
using Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Enums;

public interface IUserScoreTransactionCommandRepository : ICommandRepository<UserScoreTransaction, long>
{
    Task<UserScoreTransaction?> GetByReferenceAsync(string userId, UserRewardType transactionType, string referenceKey);
}
