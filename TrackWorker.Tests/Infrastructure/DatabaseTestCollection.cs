namespace TrackWorker.Tests.Infrastructure;

[CollectionDefinition(nameof(DatabaseTestCollection))]
public class DatabaseTestCollection : ICollectionFixture<DatabaseTestFixture>
{
}

