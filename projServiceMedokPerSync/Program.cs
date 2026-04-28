using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using projServiceAdri;
using projServiceAdri.Data;
using projServiceAdri.Data.Entities;
using System.Buffers.Text;

public static class Program
{
    public static void Main(string[] args)
    {
        // Builder
        var builder = WebApplication.CreateBuilder(args);

        // Settings
        builder.Services.AddSingleton<DbSettings>();

        // Worker
        builder.Services.AddHostedService<Worker>();
        builder.Services.AddSingleton<IConnectionStringProvider, ConnectionStringProvider>();
        //builder.Services.AddDbContext<DbContext>();
        builder.Services.AddHttpClient<IRemoteClient, RemoteClient>();

        // Web
        builder.Services.AddSingleton<LogBuffer>();
        builder.Services.AddSingleton<ISyncJob, SyncJob>();

        // Service
        builder.Host.UseWindowsService();

        // App
        var app = builder.Build();

        app.UseDefaultFiles();
        app.UseStaticFiles();

        // DbInit
        using (var scope = app.Services.CreateScope())
        {
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbInit");

            try
            {
                //var db = scope.ServiceProvider.GetRequiredService<DbContext>();
            }
            catch (Exception ex)
            {
                logger.LogCritical(ex, "DbInit failed. Service will stop.");
                throw;
            }
        }

        //API
        app.MapPost("/api/sync", async (ISyncJob job, CancellationToken ct) =>
        {
            var result = await job.TryRunAsync(ct);

            if (!result.Started)
                return Results.Conflict(new { ok = false, message = result.Message });

            return Results.Ok(new { ok = true, message = result.Message });
        });
        app.MapGet("/api/logs", (LogBuffer logs) => Results.Json(logs.ReadAll()));
        app.MapGet("/health", () => Results.Ok("OK"));

        string urlPort = builder.Configuration["apiPort"] ?? "5000";
        string urlIp = builder.Configuration["apiIP"] ?? "0.0.0.0";
        string urlProtocol = builder.Configuration["apiProtocol"] ?? "http";
        app.Urls.Add(urlProtocol + "://" + urlIp + ":" + urlPort);

        //Running App
        app.Run();
    }
}