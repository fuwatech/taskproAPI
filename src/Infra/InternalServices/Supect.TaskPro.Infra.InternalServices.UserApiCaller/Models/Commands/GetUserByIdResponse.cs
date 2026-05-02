namespace Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models.Commands;

public class GetUserByIdResponse
{
    public string UserId { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public string? ProfileImageUrl { get; set; }
    public bool IsSuccess { get; set; }
    public string? Message { get; set; }
}
