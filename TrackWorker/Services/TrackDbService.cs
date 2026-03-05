using Dapper;
using Microsoft.Data.SqlClient;
using TrackWorker.Models;

namespace TrackWorker.Services;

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

    public async Task SaveDataAsync(string rawData, long athleteId, long sportId, CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(_connectionString);
        var command = new CommandDefinition(
            "INSERT INTO Data (RawData, AthleteId, SportId) VALUES (@RawData, @AthleteId, @SportId)",
            new { RawData = rawData, AthleteId = athleteId, SportId = sportId },
            cancellationToken: cancellationToken);

        await connection.ExecuteAsync(command);
    }
}
