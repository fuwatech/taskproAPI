namespace Supect.TaskPro.Endpoints.File.Api.Models;

public class UploadProfileImageResponse
{
    public bool IsSuccess { get; set; }
    public string? Message { get; set; }
    public string? FileUrl { get; set; }
}
