namespace TrackWorker.Tests.Infrastructure;

public class DatabaseTestFixture : ICollectionFixture<DatabaseTestFixture>, IAsyncLifetime
{
    private const string DACPAC_PATH = @"C:\Users\drmcc\source\repos\TrackWorker\TrackWorker.SQL\bin\Debug\TrackWorker.SQL.dacpac";

    private Respawner _respawner = null!;
    private SqlConnection _connection = null!;

    private readonly MsSqlContainer _container = new MsSqlBuilder("mcr.microsoft.com/mssql/server:latest").Build();

    public string ConnectionString => _container.GetConnectionString();

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();

        DeployDacpacAsync();

        await InitializeRespawn();
    }

    private void DeployDacpacAsync()
    {
        var dacServices = new DacServices(this.ConnectionString);

        var connectionStringBuilder = new SqlConnectionStringBuilder(this.ConnectionString);

        using (var dacpac = DacPackage.Load(DACPAC_PATH))
        {
            dacServices.Deploy(dacpac, connectionStringBuilder.InitialCatalog, true);
        }
    }

    private async Task InitializeRespawn()
    {
        _connection = new SqlConnection(this.ConnectionString);
        await _connection.OpenAsync();
        _respawner = await Respawner.CreateAsync(_connection, new RespawnerOptions
        {
            
            TablesToIgnore = ["Sports", "Athletes"]
        });
    }

    public async Task ResetDatabaseAsync()
    {
        await _respawner.ResetAsync(_connection);
    }

    public async ValueTask DisposeAsync()
    {
        await _connection.DisposeAsync();
        await _container.DisposeAsync();
    }
}

