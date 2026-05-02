namespace Supect.TaskPro.Infra.InternalServices.FileApiCaller.Models.Commands;

public class UploadProfileImageRequest
{
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/octet-stream";
    public byte[] FileContent { get; set; } = [];
    public string? UserId { get; set; }
}
