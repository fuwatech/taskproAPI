namespace Suspect.TaskPro.Endpoints.Api;

using HealthChecks.UI.Client;
using Hangfire;
using Hangfire.PostgreSql;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.OpenApi.Models;
using OysterFx.Endpoints.Api.Extensions.DI;
using OysterFx.Endpoints.Api.ModelBindings;
using OysterFx.Infra.Auth.JwtServices;
using Supect.TaskPro.Infra.BackgroundJobs.Abstractions;
using Supect.TaskPro.Infra.BackgroundJobs.HangfireService.Services;
using Supect.TaskPro.Infra.InternalServices.UserApiCaller.Models;
using Supect.TaskPro.Infra.InternalServices.FileApiCaller.Models;
using Supect.TaskPro.Infra.PanelPayamak.KaveNegarProvider;
using Suspect.TaskPro.AppCore.AppServices.AAA.Services;
using Suspect.TaskPro.AppCore.DomainServices.OtpCodeServices;
using Suspect.TaskPro.AppCore.DomainServices.ScoringServices;
using Suspect.TaskPro.AppCore.Shared.AAA.Services;
using Suspect.TaskPro.AppCore.Shared.OtpCodeContracts.OtpCodes.DomainServices;
using Suspect.TaskPro.AppCore.Shared.ScoringContracts.DailyScores.DomainServices;
using Suspect.TaskPro.Endpoints.Api.Extensions;
using Suspect.TaskPro.Endpoints.Api.Extensions.Db;
using Suspect.TaskPro.Endpoints.Api.Extensions.Swaggers.Extentions;
using Suspect.TaskPro.Endpoints.Api.Middlewares;
using Serilog;

public static class Hosting
{
    public static WebApplication ConfigureServices(this WebApplicationBuilder builder)
    {
        IConfiguration configuration = builder.Configuration;
       

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.File("logs/log.txt", rollingInterval: RollingInterval.Day)
            .CreateLogger();

        builder.Host.UseSerilog();
        builder.Configuration.SetBasePath(builder.Environment.ContentRootPath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables();

        builder.Services.AddOysterFxApiCore("OysterFx", "Suspect.TaskPro", "Supect.TaskPro");
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddNonValidatingValidator();
        builder.Services.AddDatabase(configuration);
        //builder.Services.AddSingleton<IUserInfoService, FakeUserInfoService>();
        builder.Services.AddHealthCheckServices(configuration);
        //builder.Services.AddSwaggerGen(c =>
        //{
        //    c.SwaggerDoc("Tasks", new OpenApiInfo
        //    {
        //        Title = "TaskPro – Tasks API",
        //        Version = "v1"
        //    });
        //    c.SwaggerDoc("Wrappers", new OpenApiInfo
        //    {
        //        Title = "TaskPro – Wrappers API",
        //        Version = "v1"
        //    });
        //    c.SwaggerDoc("Auth", new OpenApiInfo
        //    {
        //        Title = "TaskPro – Auth API",
        //        Version = "v1"
        //    });
        //});

        builder.Services.AddSwaggerDocumentation("TaskPro API", "v1");

        builder.Services.AddKavehNegarPayamk(options =>
        {
            options.ServicePath = builder.Configuration["PanelPayamak:Providers:KavehNegar:ServicePath"];
        });

        var hangfireConnectionString = configuration.GetConnectionString("HangfireDb")
            ?? configuration.GetConnectionString("CommandDb");
        if (string.IsNullOrWhiteSpace(hangfireConnectionString))
            throw new InvalidOperationException("Hangfire connection string not found. Configure ConnectionStrings:HangfireDb or ConnectionStrings:CommandDb.");

        builder.Services.AddHangfire(config =>
        {
            config.SetDataCompatibilityLevel(CompatibilityLevel.Version_180).UseSimpleAssemblyNameTypeSerializer() .UseRecommendedSerializerSettings() .UsePostgreSqlStorage(hangfireConnectionString, new PostgreSqlStorageOptions  {  SchemaName = "hangfire", QueuePollInterval = TimeSpan.FromSeconds(15),  InvisibilityTimeout = TimeSpan.FromMinutes(5),    DistributedLockTimeout = TimeSpan.FromMinutes(5) });
        });
        builder.Services.AddHangfireServer(options =>
        {
            options.WorkerCount = Environment.ProcessorCount * 2;
            options.Queues = new[] { "default", "critical" };
        });
        builder.Services.AddTransient<IJobScheduler, HangfireJobScheduler>();
        builder.Services.AddTransient<UserBatchDispatcherJob>();
        builder.Services.AddTransient<ProcessUserRewardJob>();


        builder.Services.AddUserServices(builder.Configuration);
        builder.Services.AddFileServices(builder.Configuration);
        builder.Services.AddTransient<IJwtTokenGeneratorService, JwtTokenGeneratorService>();
        builder.Services.AddTransient<IOtpGeneratorDomainService, OtpGeneratorDomainService>();
        builder.Services.AddTransient<IDailyScoreCalculator, DailyScoreCalculator>();
        builder.Services.AddJwtAuthentication(configuration);
        builder.Services.AddJwtUserInfoService();
        builder.Services.AddRateLimitServices(configuration);
        return builder.Build();

    }
    public static WebApplication ConfigurePipeline(this WebApplication app)
    {
        app.UseMiddleware<ApiKeyMiddleware>();
        app.UseOysterFxApiExceptionHandler();

        if (app.Configuration.GetValue<bool>("Swagger:Enabled"))
        {
            //app.UseSwagger();
            //app.UseSwaggerUI(c =>
            //{
            //    c.SwaggerEndpoint("/swagger/Tasks/swagger.json", "Tasks API");
            //    c.SwaggerEndpoint("/swagger/Wrappers/swagger.json", "Wrappers API");
            //    c.SwaggerEndpoint("/swagger/Auth/swagger.json", "Auth API");
            //});

            app.UseSwaggerMiddleware("TaskPro API v1");
        }
        app.UseMiddleware<BusinessRuleExceptionMiddleware>();
        app.UseStatusCodePages();

        app.UseCors(delegate (CorsPolicyBuilder builder)
        {
            builder.AllowAnyOrigin();
            builder.AllowAnyHeader();
            builder.AllowAnyMethod();
        });

        app.UseHttpsRedirection();
        app.MapHealthChecks("/health", new HealthCheckOptions
        {
            Predicate = _ => true,  // Include all checks
           // ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
        });

        app.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("database"),  // Only include external dependencies
           // ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
        });

        app.MapHealthChecks("/health/live", new HealthCheckOptions
        {
            Predicate = _ => false  // No checks - just return 200 if service is reachable
        });

        if (app.Configuration.GetValue<bool>("Hangfire:Dashboard:Enabled"))
        {
            var path = app.Configuration.GetValue<string>("Hangfire:Dashboard:Path") ?? "/hangfire";
            app.UseHangfireDashboard(path);
        }

        if (app.Configuration.GetValue<bool>("Jwt:Enabled"))
        {
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseTokenProcessing();
        }

       
        var controllerBuilder = app.MapControllers();
        using (var scope = app.Services.CreateScope())
        {
            var scheduler = scope.ServiceProvider.GetRequiredService<IJobScheduler>();

            var iranTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Iran Standard Time");

            scheduler.Recurring<UserBatchDispatcherJob>(
                "daily-user-reward-dispatch",
                x => x.Execute(),
                "59 23 * * *",
                iranTimeZone
            );
            //scheduler.Enqueue<UserBatchDispatcherJob>(
            //    x => x.Execute()
            //);
        }
        return app;
    }
}










