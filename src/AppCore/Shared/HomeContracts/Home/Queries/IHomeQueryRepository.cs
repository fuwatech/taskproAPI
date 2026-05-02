namespace Suspect.TaskPro.AppCore.Shared.HomeContracts.Home.Queries;

using OysterFx.AppCore.Shared.Queries;
using Suspect.TaskPro.AppCore.Shared.HomeContracts.Home.Queries.GetHome;

public interface IHomeQueryRepository : IQueryRepository
{
    Task<GetHomeQueryResult?> QueryAsync(GetHomeQuery query);
}
