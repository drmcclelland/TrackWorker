using TrackWorker.Models;

namespace TrackWorker.Services;

public interface ITrackDbService
{
    Task<IReadOnlyList<Athlete>> GetAthletesAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<Sport>> GetSportsAsync(CancellationToken cancellationToken);
    Task SaveDataAsync(string rawData, long athleteId, long sportId, CancellationToken cancellationToken);
}
