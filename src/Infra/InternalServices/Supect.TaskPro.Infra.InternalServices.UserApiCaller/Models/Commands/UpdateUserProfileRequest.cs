namespace Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models.Commands;

public class UpdateUserProfileRequest
{
    public string UserId { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public string? ProfileImageUrl { get; set; }
}
