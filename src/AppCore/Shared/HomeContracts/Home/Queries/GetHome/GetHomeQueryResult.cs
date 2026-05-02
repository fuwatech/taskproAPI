namespace Suspect.TaskPro.AppCore.Shared.HomeContracts.Home.Queries.GetHome;

using Suspect.TaskPro.AppCore.Shared.HomeContracts.Home.Queries.Common;
using Suspect.TaskPro.AppCore.Shared.TaskContracts.WorkItems.Queries.GetAllWorkItems;

public class GetHomeQueryResult
{
    public int TotalScore { get; set; }
    public string? UserDisplayName { get; set; }
    public List<HomeUnreadNotificationDto> UnreadNotifications { get; set; } = new();
    public List<GetAllWorkItemsQueryResult> WorkItems { get; set; } = new();
    public List<DateTime> DailyNoteDates { get; set; } = new();
}
