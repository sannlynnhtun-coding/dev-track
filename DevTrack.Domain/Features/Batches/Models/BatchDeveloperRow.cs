namespace DevTrack.Features.TrainingManagement.Batches;

internal sealed class BatchDeveloperRow
{
    public int DeveloperId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? DeveloperCode { get; set; }
    public bool IsAssigned { get; set; }
}
