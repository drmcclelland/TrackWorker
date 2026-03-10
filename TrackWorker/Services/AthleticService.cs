namespace TrackWorker.Services;

public interface IAthleticService
{
    Task<string> GetAthleteData(long athlete, string sport);
}

public class AthleticService : IAthleticService
{
    private const string API_CONNECTIONSTRING_NAME = "Athletic .NET API";

    private readonly HttpClient _httpClient;

    public AthleticService(HttpClient httpClient, IConfiguration configuration)
    {
        var apiBaseAddress = configuration.GetConnectionString(API_CONNECTIONSTRING_NAME) 
            ?? throw new InvalidOperationException($"Connection string '{API_CONNECTIONSTRING_NAME}' is missing.");

        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri(apiBaseAddress);
    }

    public async Task<string> GetAthleteData(long athlete, string sport)
    {
        return await _httpClient.GetStringAsync($"AthleteBio/GetAthleteBioData?athleteId={athlete}&sport={sport}&level=0");
    }
}
