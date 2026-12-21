namespace DevTrack.Features.TrainingManagement.Batches;

internal sealed class BatchListRow
{
    public int Id { get; set; }
    public string BatchName { get; set; } = string.Empty;
    public string? MentorName { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public int? TrainingMonths { get; set; }
}
