namespace DevTrack.Features.TrainingManagement.Developers;

internal sealed class BatchRow
{
    public int BatchId { get; set; }
    public string BatchName { get; set; } = string.Empty;
    public string? MentorName { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public int? MinAttendancePercent { get; set; }
}
