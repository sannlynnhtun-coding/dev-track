namespace DevTrack.Features.TrainingManagement.Training;

internal sealed class AttendanceFormRow
{
    public int DeveloperId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Remark { get; set; }
}
