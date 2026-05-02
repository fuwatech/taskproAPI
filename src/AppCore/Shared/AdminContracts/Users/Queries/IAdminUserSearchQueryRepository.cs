namespace Suspect.TaskPro.AppCore.Shared.AdminContracts.Users.Queries;

using OysterFx.AppCore.Shared.Queries;
using Suspect.TaskPro.AppCore.Shared.AdminContracts.Users.Queries.SearchAdminUsers;

public interface IAdminUserSearchQueryRepository : IQueryRepository
{
    Task<List<SearchAdminUsersQueryResult?>> QueryAsync(SearchAdminUsersQuery query);
}
