namespace Suspect.TaskPro.Endpoints.Api.Auth;

using Microsoft.AspNetCore.Http;

public class UpdateProfileWithAvatarRequest
{
    public IFormFile? ProfileImage { get; set; }
}
