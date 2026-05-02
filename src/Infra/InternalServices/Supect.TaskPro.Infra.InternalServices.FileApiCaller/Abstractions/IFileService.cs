namespace Supect.TaskPro.Infra.InternalServices.FileApiCaller.Abstractions;

using Supect.TaskPro.Infra.InternalServices.FileApiCaller.Models.Commands;

public interface IFileService
{
    Task<UploadProfileImageResponse> UploadProfileImage(UploadProfileImageRequest request, string baseUrl = "");
}
