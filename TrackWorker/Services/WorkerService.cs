namespace TrackWorker.Services;

public class WorkerService : BackgroundService
{
    private readonly ILogger<WorkerService> _logger;
    private readonly IAthleticService _athleticService;
    private readonly ITrackDbService _trackDbService;
    private readonly IHostApplicationLifetime _hostApplicationLifetime;
    private readonly int _pollingTime;

    public WorkerService(ILogger<WorkerService> logger, IAthleticService athleticService, ITrackDbService trackDbService, IConfiguration configuration, IHostApplicationLifetime hostApplicationLifetime)
    {
        _logger = logger;
        _athleticService = athleticService;
        _trackDbService = trackDbService;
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
            var athletes = await _trackDbService.GetAthletesAsync(stoppingToken);
            var sports = await _trackDbService.GetSportsAsync(stoppingToken);

            foreach (var athlete in athletes)
            {
                foreach (var sport in sports)
                {
                    try
                    {
                        var data = await _athleticService.GetAthleteData(athlete.Code, sport.Code);
                        _logger.LogInformation("Fetched update for {Athlete} in {Sport}", athlete.Name, sport.Name);

                        await _trackDbService.SaveDataAsync(data, athlete.Id, sport.Id, stoppingToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error fetching update for {Athlete} in {Sport}", athlete.Name, sport.Name);

                        throw;
                    }
                }
            }

            await Task.Delay(_pollingTime, stoppingToken);
        }
    }
}
