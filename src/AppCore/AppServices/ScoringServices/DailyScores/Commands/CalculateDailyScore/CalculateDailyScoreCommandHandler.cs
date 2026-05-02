namespace Suspect.TaskPro.AppCore.AppServices.ScoringServices.DailyScores.Commands.CalculateDailyScore;

using OysterFx.AppCore.AppServices.Commands;
using OysterFx.AppCore.Shared.Commands;
using OysterFx.AppCore.Shared.Commands.Common;
using Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Entities;
using Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Enums;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Commands;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Commands.CalculateDailyScore;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.DomainServices;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Queries;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.UserRewards.Commands.GrantUserReward;

public class CalculateDailyScoreCommandHandler : CommandHandler<CalculateDailyScoreCommand, Guid>
{
    private readonly IDailyScoreCommandRepository _dailyScoreCommandRepository;
    private readonly IDailyScheduleMetricsQueryRepository _dailyScheduleMetricsQueryRepository;
    private readonly IDailyScoreCalculator _dailyScoreCalculator;
    private readonly ICommandBus _commandBus;

    public CalculateDailyScoreCommandHandler(
        IDailyScoreCommandRepository dailyScoreCommandRepository,
        IDailyScheduleMetricsQueryRepository dailyScheduleMetricsQueryRepository,
        IDailyScoreCalculator dailyScoreCalculator,
        ICommandBus commandBus)
    {
        _dailyScoreCommandRepository = dailyScoreCommandRepository;
        _dailyScheduleMetricsQueryRepository = dailyScheduleMetricsQueryRepository;
        _dailyScoreCalculator = dailyScoreCalculator;
        _commandBus = commandBus;
    }

    public override async Task<CommandResult<Guid>> Handle(CalculateDailyScoreCommand command)
    {
        var scoreDate = command.ScoreDate.Date;
        var userId = command.UserId;
        var metrics = await _dailyScheduleMetricsQueryRepository.GetMetricsAsync(scoreDate, userId);
        var calculation = _dailyScoreCalculator.Calculate(metrics.TotalSchedules, metrics.CompletedSchedules);

        var dailyScore = await _dailyScoreCommandRepository.GetByScoreDateAsync(scoreDate, userId);
        if (dailyScore is null)
        {
            dailyScore = DailyScore.CreateInstance(userId, scoreDate);
            await _dailyScoreCommandRepository.InsertAsync(dailyScore);
        }

        dailyScore.ApplyCalculation(
            calculation.TotalSchedules,
            calculation.CompletedSchedules,
            calculation.CompletionPercent,
            calculation.BaseScore,
            calculation.BonusScore,
            calculation.PenaltyScore,
            DateTime.UtcNow);

        await _dailyScoreCommandRepository.CommitAsync();
        await RegisterDailyRewardsAsync(userId, scoreDate, dailyScore, calculation);

        return await OkAsync(dailyScore.BusinessKey.Value);
    }

    private async Task RegisterDailyRewardsAsync(
        string userId,
        DateTime scoreDate,
        DailyScore dailyScore,
        DailyScoreCalculationResult calculation)
    {
        if (calculation.BaseScore != 0)
        {
            await _commandBus.SendAsync<GrantUserRewardCommand, Guid>(new GrantUserRewardCommand
            {
                UserId = userId,
                RewardType = UserRewardType.DailyScore,
                Points = calculation.BaseScore,
                ReferenceKey = $"daily-score:{scoreDate:yyyy-MM-dd}",
                Description = $"امتیاز روزانه برای {scoreDate:yyyy-MM-dd}.",
                NotificationTitle = "امتیاز روزانه",
                NotificationMessage = $"{calculation.BaseScore} امتیاز روزانه جهت انجام تسک ها دریافت کردید.",
                UpdateIfExists = true
            });
        }

        if (calculation.BonusScore > 0)
        {
            await _commandBus.SendAsync<GrantUserRewardCommand, Guid>(new GrantUserRewardCommand
            {
                UserId = userId,
                RewardType = UserRewardType.DailyPerfectBonus,
                Points = calculation.BonusScore,
                ReferenceKey = $"daily-perfect:{scoreDate:yyyy-MM-dd}",
                Description = $"امتیاز تشویقی {scoreDate:yyyy-MM-dd}.",
                NotificationTitle = "امتیاز تشویقی",
                NotificationMessage = $"{calculation.BonusScore} امتیاز تشویقی برای یک روز عالی.",
                UpdateIfExists = true
            });
        }

        if (calculation.PenaltyScore < 0)
        {
            await _commandBus.SendAsync<GrantUserRewardCommand, Guid>(new GrantUserRewardCommand
            {
                UserId = userId,
                RewardType = UserRewardType.DailyNoActivityPenalty,
                Points = calculation.PenaltyScore,
                ReferenceKey = $"daily-penalty:{scoreDate:yyyy-MM-dd}",
                Description = $"روز بدون فعالیت {scoreDate:yyyy-MM-dd}.",
                NotificationTitle = "جریمه برای روز بدون فعالیت",
                NotificationMessage = $"{calculation.PenaltyScore}  امیتاز جریمه برای شما جهت یک روز بدون فعالیت در نظر گرفته شد.",
                UpdateIfExists = true
            });
        }
    }
}
