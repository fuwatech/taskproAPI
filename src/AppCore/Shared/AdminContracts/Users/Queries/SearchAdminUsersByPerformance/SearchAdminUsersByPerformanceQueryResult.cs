namespace Suspect.TaskPro.AppCore.Shared.AdminContracts.Users.Queries.SearchAdminUsersByPerformance;

using Suspect.TaskPro.AppCore.Shared.AdminContracts.Users.Queries.Common;

public class SearchAdminUsersByPerformanceQueryResult
{
    public string UserId { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public int MatchedDaysCount { get; set; }
    public decimal? AverageCompletionPercent { get; set; }
    public decimal? AverageFinalPercent { get; set; }
    public List<AdminUserDailyScoreDto> MatchedDays { get; set; } = [];
}
