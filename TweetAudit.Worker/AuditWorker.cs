using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace TweetAudit.Worker;

public class AuditWorker : BackgroundService
{
    private readonly ILogger<AuditWorker> _logger;

    public AuditWorker(ILogger<AuditWorker> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Audit started.");

        await Task.Delay(3000, stoppingToken);

        _logger.LogInformation("Audit finished.");
    }
}
