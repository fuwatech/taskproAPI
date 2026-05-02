namespace Suspect.TaskPro.AppCore.Shared.TaskContracts.WorkItems.Queries.Common;

public class AdminDailyWorkItemDto
{
    public long Id { get; set; }
    public Guid BusinessKey { get; set; }
    public string? UserId { get; set; }
    public string? Title { get; set; }
    public int Weight { get; set; }
    public int Status { get; set; }
    public bool HasScheduleForDay { get; set; }
    public int TotalSchedulesForDay { get; set; }
    public int CompletedSchedulesForDay { get; set; }
}
