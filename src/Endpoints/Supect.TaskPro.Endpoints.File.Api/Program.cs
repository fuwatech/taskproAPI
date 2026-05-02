using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;
using Supect.TaskPro.Endpoints.File.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOptions<FileStorageOptions>().Bind(builder.Configuration.GetSection(FileStorageOptions.Key));

var app = builder.Build();

app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value?.ToLowerInvariant() ?? string.Empty;
    if (!path.StartsWith("/api/"))
    {
        await next();
        return;
    }

    var validKey = app.Configuration["ApiKeys:Internal"];
    if (string.IsNullOrWhiteSpace(validKey))
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsync("Internal API key is not configured.");
        return;
    }

    if (!context.Request.Headers.TryGetValue("X-Api-Key", out var extractedKey))
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        await context.Response.WriteAsync("API Key is missing.");
        return;
    }

    if (!string.Equals(extractedKey, validKey, StringComparison.Ordinal))
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        await context.Response.WriteAsync("Invalid API Key.");
        return;
    }

    await next();
});

var storageOptions = app.Services.GetRequiredService<IOptions<FileStorageOptions>>().Value;
var storageRoot = Path.GetFullPath(Path.Combine(app.Environment.ContentRootPath, storageOptions.RootPath));
Directory.CreateDirectory(storageRoot);

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(storageRoot),
    RequestPath = storageOptions.RequestPath
});

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();

