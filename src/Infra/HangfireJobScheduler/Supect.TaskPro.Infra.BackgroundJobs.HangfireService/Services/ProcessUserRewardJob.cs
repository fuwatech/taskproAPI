namespace Supect.TaskPro.Infra.BackgroundJobs.HangfireService.Services;

using OysterFx.AppCore.Shared.Commands;
using OysterFx.AppCore.Shared.DependencyInjections;
using Supect.TaskPro.Infra.BackgroundJobs.Abstractions;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.Commands.CalculateDailyScore;

public class ProcessUserRewardJob : IProcessUserRewardJob, ITransientLifetimeMarker
{
    private readonly ICommandBus _commandBus;

    public ProcessUserRewardJob(ICommandBus commandBus)
    {
        _commandBus = commandBus;
    }

    public async Task Execute(List<string> userIds)
    {
        var scoreDate = DateTime.UtcNow.Date;

        foreach (var userId in userIds.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct())
        {
            await _commandBus.SendAsync<CalculateDailyScoreCommand, Guid>(new CalculateDailyScoreCommand
            {
                UserId = userId,
                ScoreDate = scoreDate
            });
        }
    }
}
