using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using projServiceAdri.Data;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace projServiceAdri
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly ISyncJob _job;
        private readonly DbSettings _settings;
        public Worker(ILogger<Worker> logger, ISyncJob job, DbSettings settings)
        {
            _logger = logger;
            _job = job;
            _settings = settings;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    while (!stoppingToken.IsCancellationRequested)
                    {
                        // Your schedule here (e.g. every 5 minutes)
                        await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);

                        var result = await _job.TryRunAsync(stoppingToken);
                        if (!result.Started)
                            _logger.LogInformation("Skipped scheduled run: {Message}", result.Message);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during DB test");
                }

                await Task.Delay(5000, stoppingToken);
            }
        }
    }
}
