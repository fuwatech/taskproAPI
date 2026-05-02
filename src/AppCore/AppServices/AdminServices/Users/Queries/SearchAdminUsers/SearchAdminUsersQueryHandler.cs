namespace Suspect.TaskPro.AppCore.AppServices.AdminServices.Users.Queries.SearchAdminUsers;

using OysterFx.AppCore.AppServices.Queries;
using OysterFx.AppCore.Shared.Queries.Common;
using Suspect.TaskPro.AppCore.Shared.AdminContracts.Users.Queries;
using Suspect.TaskPro.AppCore.Shared.AdminContracts.Users.Queries.SearchAdminUsers;

public class SearchAdminUsersQueryHandler : QueryHandler<SearchAdminUsersQuery, List<SearchAdminUsersQueryResult?>>
{
    private readonly IAdminUserSearchQueryRepository _adminUserSearchQueryRepository;

    public SearchAdminUsersQueryHandler(IAdminUserSearchQueryRepository adminUserSearchQueryRepository)
    {
        _adminUserSearchQueryRepository = adminUserSearchQueryRepository;
    }

    public override async Task<QueryResult<List<SearchAdminUsersQueryResult?>>> ExecuteAsync(SearchAdminUsersQuery request)
    {
        var result = await _adminUserSearchQueryRepository.QueryAsync(request);
        return await AsQueryResult(result);
    }
}
