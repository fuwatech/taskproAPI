namespace Supect.TaskPro.Endpoints.Auth.Api.Models;

public class SearchUsersResponse
{
    public List<SearchUsersResponseItem> Users { get; set; } = [];
    public bool IsSuccess { get; set; }
    public string? Message { get; set; }
}
