namespace Supect.TaskPro.Infra.InternalServices.FileApiCaller.Models.Commands;

public class UploadProfileImageResponse
{
    public bool IsSuccess { get; set; }
    public string? Message { get; set; }
    public string? FileUrl { get; set; }
}
