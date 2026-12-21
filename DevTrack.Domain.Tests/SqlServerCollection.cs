namespace DevTrack.Domain.Tests;

[CollectionDefinition("SQL Server")]
public sealed class SqlServerCollection : ICollectionFixture<SqlServerCleanup>
{
}

public sealed class SqlServerCleanup : IDisposable
{
    public void Dispose()
    {
        TestDbContextFactory.Cleanup();
    }
}
