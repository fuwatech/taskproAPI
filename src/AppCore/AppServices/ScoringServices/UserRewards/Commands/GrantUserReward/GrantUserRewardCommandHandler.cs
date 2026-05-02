namespace Suspect.TaskPro.AppCore.AppServices.ScoringServices.UserRewards.Commands.GrantUserReward;

using OysterFx.AppCore.AppServices.Commands;
using OysterFx.AppCore.Shared.Commands.Common;
using Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Entities;
using Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Enums;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.UserRewards.Commands;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.UserRewards.Commands.GrantUserReward;

public class GrantUserRewardCommandHandler : CommandHandler<GrantUserRewardCommand, Guid>
{
    private readonly IUserScoreTransactionCommandRepository _userScoreTransactionCommandRepository;
    private readonly IUserRewardNotificationCommandRepository _userRewardNotificationCommandRepository;

    public GrantUserRewardCommandHandler(
        IUserScoreTransactionCommandRepository userScoreTransactionCommandRepository,
        IUserRewardNotificationCommandRepository userRewardNotificationCommandRepository)
    {
        _userScoreTransactionCommandRepository = userScoreTransactionCommandRepository;
        _userRewardNotificationCommandRepository = userRewardNotificationCommandRepository;
    }

    public override async Task<CommandResult<Guid>> Handle(GrantUserRewardCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.UserId))
            return await FailAsync("User id is required.");

        if (string.IsNullOrWhiteSpace(command.ReferenceKey))
            return await FailAsync("Reference key is required.");

        if (command.Points == 0)
            return await FailAsync("Points cannot be zero.");

        var occurredAt = command.OccurredAt ?? DateTime.UtcNow;
        var title = BuildNotificationTitle(command);
        var message = BuildNotificationMessage(command);

        var existingTransaction = await _userScoreTransactionCommandRepository.GetByReferenceAsync(
            command.UserId,
            command.RewardType,
            command.ReferenceKey);

        if (existingTransaction is not null)
        {
            if (!command.UpdateIfExists)
                return await OkAsync(existingTransaction.BusinessKey.Value);

            existingTransaction.Update(command.Points, command.Description, occurredAt);

            if (command.CreateNotification)
            {
                var existingNotification = await _userRewardNotificationCommandRepository
                    .GetByRelatedTransactionBusinessKeyAsync(existingTransaction.BusinessKey.Value);

                if (existingNotification is null)
                {
                    await _userRewardNotificationCommandRepository.InsertAsync(
                        UserRewardNotification.CreateInstance(
                            command.UserId,
                            command.RewardType,
                            command.Points,
                            title,
                            message,
                            existingTransaction.BusinessKey.Value,
                            occurredAt));
                }
                else
                {
                    existingNotification.Update(command.Points, title, message, occurredAt);
                }
            }

            await _userScoreTransactionCommandRepository.CommitAsync();
            return await OkAsync(existingTransaction.BusinessKey.Value);
        }

        var transaction = UserScoreTransaction.CreateInstance(
            command.UserId,
            command.RewardType,
            command.Points,
            command.ReferenceKey,
            command.Description,
            occurredAt);

        await _userScoreTransactionCommandRepository.InsertAsync(transaction);

        if (command.CreateNotification)
        {
            await _userRewardNotificationCommandRepository.InsertAsync(
                UserRewardNotification.CreateInstance(
                    command.UserId,
                    command.RewardType,
                    command.Points,
                    title,
                    message,
                    transaction.BusinessKey.Value,
                    occurredAt));
        }

        await _userScoreTransactionCommandRepository.CommitAsync();
        return await OkAsync(transaction.BusinessKey.Value);
    }

    private static string BuildNotificationTitle(GrantUserRewardCommand command)
        => !string.IsNullOrWhiteSpace(command.NotificationTitle)
            ? command.NotificationTitle
            : command.RewardType switch
            {
                UserRewardType.SignupBonus => "Signup bonus",
                UserRewardType.AffiliateBonus => "Referral bonus",
                UserRewardType.DailyScore => "Daily score",
                UserRewardType.DailyPerfectBonus => "Perfect day bonus",
                UserRewardType.DailyNoActivityPenalty => "No activity penalty",
                _ => "New score"
            };

    private static string BuildNotificationMessage(GrantUserRewardCommand command)
        => !string.IsNullOrWhiteSpace(command.NotificationMessage)
            ? command.NotificationMessage
            : command.RewardType switch
            {
                UserRewardType.SignupBonus => $"{command.Points} points were added for signup.",
                UserRewardType.AffiliateBonus => $"{command.Points} points were added for referral.",
                UserRewardType.DailyScore => $"{command.Points} points were registered for daily score.",
                UserRewardType.DailyPerfectBonus => $"{command.Points} bonus point was added for a perfect day.",
                UserRewardType.DailyNoActivityPenalty => $"{command.Points} point was registered for no daily activity.",
                _ => $"{command.Points} points were registered."
            };
}
