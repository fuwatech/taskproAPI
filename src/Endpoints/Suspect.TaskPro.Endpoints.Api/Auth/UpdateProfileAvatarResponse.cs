namespace Suspect.TaskPro.Endpoints.Api.Auth;

public class UpdateProfileAvatarResponse
{
    public bool IsSuccess { get; set; }
    public string? Message { get; set; }
    public string? ProfileImageUrl { get; set; }
}
