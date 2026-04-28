public interface ISyncJob
{
    /// <summary>Starts the job if it isn't already running.</summary>
    Task<JobRunResult> TryRunAsync(CancellationToken ct);
}

public sealed record JobRunResult(bool Started, string Message);
