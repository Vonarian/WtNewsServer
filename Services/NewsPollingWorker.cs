namespace WtNewsServer.Services;

public class NewsPollingWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<NewsPollingWorker> logger) : BackgroundService
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(30);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {

        using var timer = new PeriodicTimer(PollInterval);

        do
        {
            await RunSyncOnceAsync(stoppingToken);
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task RunSyncOnceAsync(CancellationToken ct)
    {
        try
        {
            // Open a fresh DI scope (gets a clean NewsDbContext, disposes it right after)
            using var scope = scopeFactory.CreateScope();
            var syncService = scope.ServiceProvider.GetRequiredService<NewsSyncService>();

            var added = await syncService.SyncAsync(ct);

            if (added.Count > 0 && logger.IsEnabled(LogLevel.Information))
            {
                logger.LogInformation("Synced {Count} new War Thunder articles.", added.Count);
            }
            else
            {
                logger.LogInformation("Poll complete — no new articles.");
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // Normal shutdown (Ctrl+C), don't log as an error
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to scrape War Thunder news. Will retry next tick.");
        }
    }
}