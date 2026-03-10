namespace TrackWorker.Tests.Infrastructure;

[Collection(nameof(DatabaseTestCollection))]
public abstract class DatabaseTest : IAsyncLifetime
{
    private readonly DatabaseTestFixture _databaseTestFixture;

    public DatabaseTest(DatabaseTestFixture databaseTestFixture)
    {
        _databaseTestFixture = databaseTestFixture;
    }

    public ValueTask InitializeAsync() => ValueTask.CompletedTask;

    public async ValueTask DisposeAsync() => await _databaseTestFixture.ResetDatabaseAsync();
}
