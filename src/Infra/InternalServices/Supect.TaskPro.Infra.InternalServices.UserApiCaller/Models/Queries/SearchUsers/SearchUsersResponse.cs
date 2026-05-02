namespace Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models.Queries.SearchUsers;

public class SearchUsersResponse
{
    public List<SearchUsersResponseItem> Users { get; set; } = [];
    public bool IsSuccess { get; set; }
    public string? Message { get; set; }
}
