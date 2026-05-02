namespace Supect.TaskPro.Endpoints.Auth.Api.Models;

public class GetUsersByIdsRequest
{
    public List<string> UserIds { get; set; } = [];
}
