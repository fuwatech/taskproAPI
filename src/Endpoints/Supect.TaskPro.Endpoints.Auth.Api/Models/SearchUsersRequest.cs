namespace Supect.TaskPro.Endpoints.Auth.Api.Models;

public class SearchUsersRequest
{
    public string? UserId { get; set; }
    public string? MobileNumber { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}
