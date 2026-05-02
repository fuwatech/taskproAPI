namespace Supect.TaskPro.Endpoints.File.Api.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Supect.TaskPro.Endpoints.File.Api.Models;

[ApiController]
[Route("api/files")]
public class FilesController : ControllerBase
{
    private readonly FileStorageOptions _storageOptions;
    private readonly IWebHostEnvironment _environment;

    public FilesController(IOptions<FileStorageOptions> storageOptions, IWebHostEnvironment environment)
    {
        _storageOptions = storageOptions.Value;
        _environment = environment;
    }

    [HttpPost("upload")]
    [HttpPost("upload/profile-image")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(10 * 1024 * 1024)]
    public async Task<IActionResult> UploadProfileImage([FromForm] IFormFile? file, [FromForm] string? userId)
    {
        if (file is null || file.Length <= 0)
        {
            return BadRequest(new UploadProfileImageResponse
            {
                IsSuccess = false,
                Message = "File is required."
            });
        }

        if (file.Length > _storageOptions.MaxFileSizeBytes)
        {
            return BadRequest(new UploadProfileImageResponse
            {
                IsSuccess = false,
                Message = $"File size must be less than {_storageOptions.MaxFileSizeBytes} bytes."
            });
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(extension) || !_storageOptions.AllowedExtensions.Contains(extension))
        {
            return BadRequest(new UploadProfileImageResponse
            {
                IsSuccess = false,
                Message = "File extension is not allowed."
            });
        }

        var storageRoot = Path.GetFullPath(Path.Combine(_environment.ContentRootPath, _storageOptions.RootPath));
        var safeUserSegment = SanitizeSegment(userId);
        var dateSegment = DateTime.UtcNow.ToString("yyyyMMdd");
        var relativeFolder = Path.Combine("uploads", safeUserSegment, dateSegment);
        var physicalFolder = Path.Combine(storageRoot, relativeFolder);

        Directory.CreateDirectory(physicalFolder);

        var newFileName = $"{Guid.NewGuid():N}{extension}";
        var physicalPath = Path.Combine(physicalFolder, newFileName);

        await using (var stream = System.IO.File.Create(physicalPath))
        {
            await file.CopyToAsync(stream);
        }

        var normalizedRelativeFolder = relativeFolder.Replace("\\", "/");
        var requestPath = _storageOptions.RequestPath.TrimEnd('/');
        var filePath = $"{requestPath}/{normalizedRelativeFolder}/{newFileName}";

        var baseUrl = string.IsNullOrWhiteSpace(_storageOptions.PublicBaseUrl)
            ? $"{Request.Scheme}://{Request.Host}"
            : _storageOptions.PublicBaseUrl.TrimEnd('/');

        return Ok(new UploadProfileImageResponse
        {
            IsSuccess = true,
            FileUrl = $"{baseUrl}{filePath}"
        });
    }

    private static string SanitizeSegment(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return "anonymous";

        var invalidChars = Path.GetInvalidFileNameChars();
        var cleaned = new string(value.Trim().Select(ch => invalidChars.Contains(ch) ? '_' : ch).ToArray());
        return string.IsNullOrWhiteSpace(cleaned) ? "anonymous" : cleaned;
    }
}
