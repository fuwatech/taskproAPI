namespace Suspect.TaskPro.AppCore.Shared.HomeContracts.Home.Queries.GetHome;

using OysterFx.AppCore.Shared.Queries;

public class GetHomeQuery : IQuery<GetHomeQueryResult?>
{
    public static GetHomeQuery CreateInstance() => new();
}
