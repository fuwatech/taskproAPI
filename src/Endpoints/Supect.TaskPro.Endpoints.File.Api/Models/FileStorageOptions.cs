namespace Supect.TaskPro.Endpoints.File.Api.Models;

public class FileStorageOptions
{
    public static string Key = "FileStorage";

    public string RootPath { get; set; } = "Storage";

    public string RequestPath { get; set; } = "/files";

    public string? PublicBaseUrl { get; set; }

    public long MaxFileSizeBytes { get; set; } = 5 * 1024 * 1024;

    public string[] AllowedExtensions { get; set; } = [".jpg", ".jpeg", ".png", ".webp"];
}
