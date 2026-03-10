namespace TrackWorker.Services;

public interface ITrackDbService
{
    Task<IReadOnlyList<Athlete>> GetAthletesAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<Sport>> GetSportsAsync(CancellationToken cancellationToken);
    Task SaveDataAsync(long athleteId, long sportId, string rawData, CancellationToken cancellationToken);
}

public class TrackDbService : ITrackDbService
{
    private const string DB_CONNECTIONSTRING_NAME = "TrackDB";

    private readonly string _connectionString;

    public TrackDbService(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString(DB_CONNECTIONSTRING_NAME)
            ?? throw new InvalidOperationException($"Connection string '{DB_CONNECTIONSTRING_NAME}' is missing.");
    }

    public async Task<IReadOnlyList<Athlete>> GetAthletesAsync(CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(_connectionString);
        var command = new CommandDefinition("SELECT Id, Name, Code FROM Athletes", cancellationToken: cancellationToken);
        var athletes = await connection.QueryAsync<Athlete>(command);

        return athletes.ToList();
    }

    public async Task<IReadOnlyList<Sport>> GetSportsAsync(CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(_connectionString);
        var command = new CommandDefinition("SELECT Id, Name, Code FROM Sports", cancellationToken: cancellationToken);
        var sports = await connection.QueryAsync<Sport>(command);

        return sports.ToList();
    }

    public async Task SaveDataAsync(long athleteId, long sportId, string rawData, CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(_connectionString);

        var parameters = new { AthleteId = athleteId, SportId = sportId, RawData = rawData };

        var command = new CommandDefinition(
            "INSERT INTO Data (AthleteId, SportId, RawData) VALUES (@AthleteId, @SportId, @RawData)",
            parameters,
            cancellationToken: cancellationToken);

        await connection.ExecuteAsync(command);
    }
}
