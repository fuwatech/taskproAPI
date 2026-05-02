namespace Suspect.TaskPro.AppCore.Shared.AdminContracts.Users.Queries.SearchAdminUsers;

using OysterFx.AppCore.Shared.Queries;

public class SearchAdminUsersQuery : IQuery<List<SearchAdminUsersQueryResult?>>
{
    public string? UserId { get; set; }
    public string? MobileNumber { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}
