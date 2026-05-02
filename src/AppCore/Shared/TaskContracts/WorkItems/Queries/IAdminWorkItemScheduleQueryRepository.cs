namespace Suspect.TaskPro.AppCore.Shared.TaskContracts.WorkItems.Queries;

using OysterFx.AppCore.Shared.Queries;
using Suspect.TaskPro.AppCore.Shared.TaskContracts.WorkItems.Queries.Common;

public interface IAdminWorkItemScheduleQueryRepository : IQueryRepository
{
    Task<List<AdminDailyWorkItemDto>> GetUserDailySchedulesAsync(string userId, DateTime scheduledDate);
}
