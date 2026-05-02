namespace Supect.TaskPro.Infra.InternalServices.FileApiCaller.Models.Constants;

public class FileServiceOptions
{
    public static string Key = "FileService";
    public string BaseURL { get; set; } = default!;
    public string ApiKey { get; set; } = string.Empty;
    public int TimeoutMs { get; set; } = 60000;
}
