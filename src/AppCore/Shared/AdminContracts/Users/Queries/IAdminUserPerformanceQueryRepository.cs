namespace Suspect.TaskPro.AppCore.Shared.AdminContracts.Users.Queries;

using OysterFx.AppCore.Shared.Queries;
using Suspect.TaskPro.AppCore.Shared.AdminContracts.Users.Queries.SearchAdminUsersByPerformance;

public interface IAdminUserPerformanceQueryRepository : IQueryRepository
{
    Task<List<SearchAdminUsersByPerformanceQueryResult?>> QueryAsync(SearchAdminUsersByPerformanceQuery query);
}
