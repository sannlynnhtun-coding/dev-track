using System.Collections.Concurrent;

namespace DevTrack.Domain.Shared.Database;

public static class DatabaseQueries
{
    private static readonly ConcurrentDictionary<string, string> queries = new(StringComparer.Ordinal);

    public static string Get(string name)
    {
        return queries.GetOrAdd(name, static queryName =>
        {
            using var stream = typeof(DatabaseQueries).Assembly.GetManifestResourceStream($"DevTrack.Queries.{queryName}.sql")
                ?? throw new InvalidOperationException($"Database query {queryName} is unavailable.");
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        });
    }
}
