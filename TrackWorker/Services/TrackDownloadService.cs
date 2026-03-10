namespace TrackWorker.Services;

public interface ITrackDownloadService
{
    Task DownloadLatestDataAsync(CancellationToken stoppingToken);
}

public class TrackDownloadService : ITrackDownloadService
{
    private readonly ILogger<TrackDownloadService> _logger;
    private readonly ITrackDbService _trackDbService;
    private readonly IAthleticService _athleticService;

    public TrackDownloadService(ITrackDbService trackDbService, IAthleticService athleticService, ILogger<TrackDownloadService> logger)
    {
        _trackDbService = trackDbService;
        _athleticService = athleticService;
        _logger = logger;
    }

    public async Task DownloadLatestDataAsync(CancellationToken stoppingToken)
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

                    await _trackDbService.SaveDataAsync(athlete.Id, sport.Id, data, stoppingToken);
                }
                catch (Exception)
                {
                    _logger.LogError("Error fetching update for {Athlete} in {Sport}", athlete.Name, sport.Name);

                    throw;
                }
            }
        }

    }
}
