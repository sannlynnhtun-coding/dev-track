using DevTrack.Database.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace DevTrack.Domain.Tests;

internal static class TestDbContextFactory
{
    private static readonly List<string> Databases = [];
    private static readonly object DatabaseLock = new();

    public static DevTrackDbContext Create()
    {
        var options = new DbContextOptionsBuilder<DevTrackDbContext>().UseSqlite(CreateDatabase()).Options;
        return new DevTrackDbContext(options);
    }

    public static string CreateDatabase()
    {
        var path = Path.Combine(Path.GetTempPath(), $"DevTrackTest_{Guid.NewGuid():N}.db");
        lock (DatabaseLock)
        {
            Databases.Add(path);
        }

        var settings = new SqliteConnectionStringBuilder { DataSource = path, ForeignKeys = true };
        using var database = new SqliteConnection(settings.ConnectionString);
        database.Open();
        using var command = database.CreateCommand();
        command.CommandText = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "database", "schema.sql"));
        command.ExecuteNonQuery();
        return settings.ConnectionString;
    }

    public static void Cleanup()
    {
        SqliteConnection.ClearAllPools();
        foreach (var path in Databases)
        {
            File.Delete(path);
            File.Delete(path + "-wal");
            File.Delete(path + "-shm");
        }
    }
}
