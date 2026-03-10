namespace TrackWorker;

class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly ITrackDownloadService _trackDownloadService;
    private readonly IHostApplicationLifetime _hostApplicationLifetime;
    private readonly int _pollingTime;

    public Worker(ILogger<Worker> logger, ITrackDownloadService trackDownloadService, IConfiguration configuration, IHostApplicationLifetime hostApplicationLifetime)
    {
        _logger = logger;
        _trackDownloadService = trackDownloadService;
        _hostApplicationLifetime = hostApplicationLifetime;
        _pollingTime = configuration.GetValue("PollingTime", 10_000); // Default to 10 seconds if not set
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await DoWork(stoppingToken);
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("Worker service cancelled");
            Environment.ExitCode = -1;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Worker service error");
            Environment.ExitCode = -2;
        }
        finally
        {
            _hostApplicationLifetime.StopApplication();
        }
    }

    private async Task DoWork(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await _trackDownloadService.DownloadLatestDataAsync(stoppingToken);

            await Task.Delay(_pollingTime, stoppingToken);
        }
    }
}
