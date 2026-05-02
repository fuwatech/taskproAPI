namespace Suspect.TaskPro.AppCore.Domain.ScoringAggregate.Enums;

public enum UserRewardType : byte
{
    DailyScore = 1,
    SignupBonus = 2,
    AffiliateBonus = 3,
    ManualAdjustment = 4,
    DailyPerfectBonus = 5,
    DailyNoActivityPenalty = 6
}
