namespace Suspect.TaskPro.Infra.Persistence.Postgres.Commands.Scoring.UserRewards;

using Microsoft.EntityFrameworkCore;
using OysterFx.Infra.Persistence.RDB.Commands;
using Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Entities;
using Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Enums;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.UserRewards.Commands;

public class UserScoreTransactionCommandRepository : CommandRepository<UserScoreTransaction, AppCommandDbContext>, IUserScoreTransactionCommandRepository
{
    public UserScoreTransactionCommandRepository(AppCommandDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<UserScoreTransaction?> GetByReferenceAsync(string userId, UserRewardType transactionType, string referenceKey)
    {
        return await _dbContext.UserScoreTransactions.FirstOrDefaultAsync(x =>
            x.UserId == userId &&
            x.TransactionType == transactionType &&
            x.ReferenceKey == referenceKey);
    }
}
