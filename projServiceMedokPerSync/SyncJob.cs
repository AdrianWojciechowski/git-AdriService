using Microsoft.EntityFrameworkCore;
using projServiceAdri;
using projServiceAdri.Data;
using projServiceAdri.Data.Entities;
using System.Linq;
using System.Threading;

public sealed class SyncJob : ISyncJob
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<SyncJob> _logger;
    private readonly LogBuffer _logs;
    private readonly IRemoteClient _remoteClient;

    private readonly SemaphoreSlim _gate = new(1, 1);

    public SyncJob(
        IServiceScopeFactory scopeFactory,
        ILogger<SyncJob> logger,
        LogBuffer logs,
        IRemoteClient remoteClient)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _logs = logs;
        _remoteClient = remoteClient;
    }

    public async Task<JobRunResult> TryRunAsync(CancellationToken ct)
    {
        // 0ms wait: if already running -> don't start another
        if (!await _gate.WaitAsync(0, ct))
            return new JobRunResult(false, "Job is already running.");

        try
        {
            await RunInternalAsync(ct);
            return new JobRunResult(true, "Job finished.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Sync job failed");
            _logs.Add($"ERROR: {ex.Message}");
            return new JobRunResult(true, $"Job failed: {ex.Message}");
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task RunInternalAsync(CancellationToken ct)
    {
        _logs.Add("SYNC started...");

        // Do stuff

        // await db.SaveChangesAsync(ct);
    }
}
