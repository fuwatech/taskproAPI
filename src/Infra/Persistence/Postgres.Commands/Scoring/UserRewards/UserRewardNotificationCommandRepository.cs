namespace Suspect.TaskPro.Infra.Persistence.Postgres.Commands.Scoring.UserRewards;

using Microsoft.EntityFrameworkCore;
using OysterFx.Infra.Persistence.RDB.Commands;
using Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Entities;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.UserRewards.Commands;

public class UserRewardNotificationCommandRepository : CommandRepository<UserRewardNotification, AppCommandDbContext>, IUserRewardNotificationCommandRepository
{
    public UserRewardNotificationCommandRepository(AppCommandDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<UserRewardNotification?> GetByRelatedTransactionBusinessKeyAsync(Guid relatedTransactionBusinessKey)
    {
        return await _dbContext.UserRewardNotifications.FirstOrDefaultAsync(x =>
            x.RelatedTransactionBusinessKey == relatedTransactionBusinessKey);
    }
}
