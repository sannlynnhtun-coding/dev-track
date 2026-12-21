namespace DevTrack.WebApp.Shared.Export;

internal static class Csv
{
    public static string Escape(string? value)
    {
        return $"\"{value?.Replace("\"", "\"\"")}\"";
    }
}
