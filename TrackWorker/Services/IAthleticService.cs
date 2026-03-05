namespace TrackWorker.Services;

public interface IAthleticService
{
    Task<string> GetAthleteData(long athlete, string sport);
}
