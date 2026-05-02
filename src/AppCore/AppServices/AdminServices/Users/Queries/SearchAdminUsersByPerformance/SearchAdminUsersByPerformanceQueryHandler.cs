namespace Suspect.TaskPro.AppCore.AppServices.AdminServices.Users.Queries.SearchAdminUsersByPerformance;

using OysterFx.AppCore.AppServices.Queries;
using OysterFx.AppCore.Shared.Queries.Common;
using Suspect.TaskPro.AppCore.Shared.AdminContracts.Users.Queries;
using Suspect.TaskPro.AppCore.Shared.AdminContracts.Users.Queries.SearchAdminUsersByPerformance;

public class SearchAdminUsersByPerformanceQueryHandler
    : QueryHandler<SearchAdminUsersByPerformanceQuery, List<SearchAdminUsersByPerformanceQueryResult?>>
{
    private readonly IAdminUserPerformanceQueryRepository _adminUserPerformanceQueryRepository;

    public SearchAdminUsersByPerformanceQueryHandler(IAdminUserPerformanceQueryRepository adminUserPerformanceQueryRepository)
    {
        _adminUserPerformanceQueryRepository = adminUserPerformanceQueryRepository;
    }

    public override async Task<QueryResult<List<SearchAdminUsersByPerformanceQueryResult?>>> ExecuteAsync(
        SearchAdminUsersByPerformanceQuery request)
    {
        var result = await _adminUserPerformanceQueryRepository.QueryAsync(request);
        return await AsQueryResult(result);
    }
}
