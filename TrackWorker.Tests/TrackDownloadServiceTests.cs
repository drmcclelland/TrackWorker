namespace TrackWorker.Tests;

public class TrackDownloadServiceTests : DatabaseTest
{
    private readonly DatabaseTestFixture _fixture;
    private readonly TrackDbService _trackDbService;
    private readonly TrackDownloadService _sut;

    public TrackDownloadServiceTests(DatabaseTestFixture fixture) : base(fixture)
    {
        _fixture = fixture;

        var mockAthleticService = Substitute.For<IAthleticService>();
        mockAthleticService.GetAthleteData(Arg.Any<long>(), Arg.Any<string>())
            .ReturnsForAnyArgs(parameters =>
            {
                var json = JsonSerializer.Serialize(new { AthleteId = parameters.Arg<long>(), Sport = parameters.Arg<string>() });
                return json;
            });

        var inMemorySettings = new Dictionary<string, string?>
        {
            {"ConnectionStrings:TrackDB", _fixture.ConnectionString},
        };

        var mockConfiguration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();

        _trackDbService = new TrackDbService(mockConfiguration);

        _sut = new TrackDownloadService(_trackDbService, mockAthleticService, new NullLogger<TrackDownloadService>());
    }


    [Fact]
    public async Task Before_Download_RecordCount_Check()
    {
        var counts = await GetRecordCounts();

        Console.WriteLine($"Before Download - Athlete count: {counts.AthleteCount}, Sport count: {counts.SportCount}, Data count: {counts.DataCount}");

        Assert.Equal(0, counts.DataCount);
    }


    [Fact]
    public async Task After_Download_RecordCount_Check()
    {
        await _sut.DownloadLatestDataAsync(TestContext.Current.CancellationToken);

        var counts = await GetRecordCounts();

        Console.WriteLine($"After Download - Athlete count: {counts.AthleteCount}, Sport count: {counts.SportCount}, Data count: {counts.DataCount}");

        Assert.Equal(counts.AthleteCount * counts.SportCount, counts.DataCount);
    }


    private async Task<(int AthleteCount, int SportCount, int DataCount)> GetRecordCounts()
    {
        using var connection = new SqlConnection(_fixture.ConnectionString);
        await connection.OpenAsync(TestContext.Current.CancellationToken);

        var athleteCount = await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Athletes", TestContext.Current.CancellationToken);
        var sportCount = await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Sports", TestContext.Current.CancellationToken);
        var dataCount = await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Data", TestContext.Current.CancellationToken);

        return (AthleteCount: athleteCount, SportCount: sportCount, DataCount: dataCount);
    }
}
