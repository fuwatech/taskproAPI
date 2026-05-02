namespace Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models.Queries.SearchUsers;

public class SearchUsersRequest
{
    public string? UserId { get; set; }
    public string? MobileNumber { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}
