namespace Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models.Queries.GetUsersByIds;

public class GetUsersByIdsResponse
{
    public List<GetUsersByIdsResponseItem> Users { get; set; } = [];
    public bool IsSuccess { get; set; }
    public string? Message { get; set; }
}
