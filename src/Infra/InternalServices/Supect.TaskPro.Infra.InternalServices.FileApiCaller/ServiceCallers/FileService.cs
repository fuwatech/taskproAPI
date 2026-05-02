namespace Supect.TaskPro.Infra.InternalServices.FileApiCaller.ServiceCallers;

using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Supect.TaskPro.Infra.InternalServices.FileApiCaller.Abstractions;
using Supect.TaskPro.Infra.InternalServices.FileApiCaller.Models.Commands;
using Supect.TaskPro.Infra.InternalServices.FileApiCaller.Models.Constants;

public class FileService : IFileService
{
    private readonly HttpClient _httpClient;
    private readonly IOptions<FileServiceOptions> _options;

    public FileService(HttpClient httpClient, IOptions<FileServiceOptions> options)
    {
        _httpClient = httpClient;
        _options = options;
    }

    public async Task<UploadProfileImageResponse> UploadProfileImage(UploadProfileImageRequest request, string baseUrl = "")
    {
        try
        {
            if (request.FileContent.Length == 0)
            {
                return new UploadProfileImageResponse
                {
                    IsSuccess = false,
                    Message = "File content is required."
                };
            }

            if (string.IsNullOrWhiteSpace(request.FileName))
            {
                return new UploadProfileImageResponse
                {
                    IsSuccess = false,
                    Message = "File name is required."
                };
            }

            var timeoutMs = _options.Value.TimeoutMs <= 0 ? 60000 : _options.Value.TimeoutMs;
            using var cts = new CancellationTokenSource(timeoutMs);

            var baseUrlValue = string.IsNullOrWhiteSpace(baseUrl) ? _options.Value.BaseURL : baseUrl;
            var url = $"{baseUrlValue.TrimEnd('/')}/api/files/upload";

            using var requestMessage = new HttpRequestMessage(HttpMethod.Post, url);
            if (!string.IsNullOrWhiteSpace(_options.Value.ApiKey))
                requestMessage.Headers.TryAddWithoutValidation("X-Api-Key", _options.Value.ApiKey);

            using var form = new MultipartFormDataContent();
            var fileContent = new ByteArrayContent(request.FileContent);
            fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse(string.IsNullOrWhiteSpace(request.ContentType)
                ? "application/octet-stream"
                : request.ContentType);

            form.Add(fileContent, "file", request.FileName);
            if (!string.IsNullOrWhiteSpace(request.UserId))
                form.Add(new StringContent(request.UserId), "userId");

            requestMessage.Content = form;

            var httpResponse = await _httpClient.SendAsync(requestMessage, cts.Token);
            var content = await httpResponse.Content.ReadAsStringAsync(cts.Token);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var parsed = JsonSerializer.Deserialize<UploadProfileImageResponse>(content, options)
                ?? new UploadProfileImageResponse();

            if (!httpResponse.IsSuccessStatusCode)
            {
                parsed.IsSuccess = false;
                if (string.IsNullOrWhiteSpace(parsed.Message))
                    parsed.Message = $"File service returned status {(int)httpResponse.StatusCode}.";
            }

            return parsed;
        }
        catch (Exception ex)
        {
            return new UploadProfileImageResponse
            {
                IsSuccess = false,
                Message = $"Error occurred while uploading profile image: {ex.Message}"
            };
        }
    }
}


