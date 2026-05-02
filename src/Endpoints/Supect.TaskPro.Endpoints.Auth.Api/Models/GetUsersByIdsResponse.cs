namespace Supect.TaskPro.Endpoints.Auth.Api.Models;

public class GetUsersByIdsResponse
{
    public List<GetUsersByIdsResponseItem> Users { get; set; } = [];
    public bool IsSuccess { get; set; }
    public string? Message { get; set; }
}
