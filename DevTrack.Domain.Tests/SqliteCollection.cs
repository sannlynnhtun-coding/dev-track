namespace DevTrack.Domain.Tests;

[CollectionDefinition("SQLite")]
public sealed class SqliteCollection : ICollectionFixture<SqliteCleanup>
{
}

public sealed class SqliteCleanup : IDisposable
{
    public void Dispose()
    {
        TestDbContextFactory.Cleanup();
    }
}
