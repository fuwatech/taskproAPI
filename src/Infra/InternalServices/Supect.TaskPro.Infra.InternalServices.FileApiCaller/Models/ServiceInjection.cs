namespace Supect.TaskPro.Infra.InternalServices.FileApiCaller.Models;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Supect.TaskPro.Infra.InternalServices.FileApiCaller.Abstractions;
using Supect.TaskPro.Infra.InternalServices.FileApiCaller.Models.Constants;
using Supect.TaskPro.Infra.InternalServices.FileApiCaller.ServiceCallers;

public static class ServiceInjection
{
    public static IServiceCollection AddFileServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<FileServiceOptions>().Bind(configuration.GetSection(FileServiceOptions.Key));
        services.AddHttpClient<IFileService, FileService>();
        return services;
    }
}
