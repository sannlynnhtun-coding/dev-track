using System.Text.RegularExpressions;
using DevTrack.Database.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DevTrack.Domain.Tests;

internal static class TestDbContextFactory
{
    private static readonly List<string> Databases = [];
    private static readonly object DatabaseLock = new();

    public static DevTrackDbContext Create()
    {
        var options = new DbContextOptionsBuilder<DevTrackDbContext>().UseSqlServer(CreateDatabase()).Options;
        return new DevTrackDbContext(options);
    }

    public static string CreateDatabase(bool useFixtureIds = true)
    {
        var databaseName = $"DevTrackTest_{Guid.NewGuid():N}";
        var settings = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("DEVTRACK_TEST_SQL")
            ?? "Server=.;Integrated Security=True;TrustServerCertificate=True") { InitialCatalog = "master" };
        using (var connection = new SqlConnection(settings.ConnectionString))
        {
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = $"CREATE DATABASE [{databaseName}]";
            command.ExecuteNonQuery();
        }

        settings.InitialCatalog = databaseName;
        lock (DatabaseLock)
        {
            Databases.Add(settings.ConnectionString);
        }

        using var database = new SqlConnection(settings.ConnectionString);
        database.Open();
        // Scenario fixtures supply explicit IDs; a sequence also permits generated IDs.
        var schema = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "database", "schema.sql"));
        if (useFixtureIds)
        {
            Execute(database, "CREATE SEQUENCE dbo.TestIds AS int START WITH 1000;");
            schema = Regex.Replace(schema, @"\bId\s+INT\s+IDENTITY\s+PRIMARY KEY", "Id int DEFAULT NEXT VALUE FOR dbo.TestIds PRIMARY KEY", RegexOptions.IgnoreCase);
        }
        Execute(database, schema);
        Execute(database, File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "database", "queries.sql")));
        return settings.ConnectionString;
    }

    private static void Execute(SqlConnection connection, string script)
    {
        foreach (var batch in Regex.Split(script, @"^GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase))
        {
            if (string.IsNullOrWhiteSpace(batch))
            {
                continue;
            }

            using var command = connection.CreateCommand();
            command.CommandText = batch;
            command.ExecuteNonQuery();
        }
    }

    public static void Cleanup()
    {
        SqlConnection.ClearAllPools();
        foreach (var connectionString in Databases)
        {
            var settings = new SqlConnectionStringBuilder(connectionString);
            var databaseName = settings.InitialCatalog;
            settings.InitialCatalog = "master";
            using var connection = new SqlConnection(settings.ConnectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = $"ALTER DATABASE [{databaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{databaseName}]";
            command.ExecuteNonQuery();
        }
    }
}
