namespace Suspect.TaskPro.AppCore.AppServices.HomeServices.Home.Queries.GetHome;

using OysterFx.AppCore.AppServices.Queries;
using OysterFx.AppCore.Shared.Queries.Common;
using Suspect.TaskPro.AppCore.Shared.HomeContracts.Home.Queries;
using Suspect.TaskPro.AppCore.Shared.HomeContracts.Home.Queries.GetHome;

public class GetHomeQueryHandler : QueryHandler<GetHomeQuery, GetHomeQueryResult?>
{
    private readonly IHomeQueryRepository _homeQueryRepository;

    public GetHomeQueryHandler(IHomeQueryRepository homeQueryRepository)
    {
        _homeQueryRepository = homeQueryRepository;
    }

    public override async Task<QueryResult<GetHomeQueryResult?>> ExecuteAsync(GetHomeQuery request)
    {
        var queryResult = await _homeQueryRepository.QueryAsync(request);
        return await AsQueryResult(queryResult);
    }
}
