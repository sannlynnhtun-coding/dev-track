namespace DevTrack.Features.TrainingManagement.Developers;

internal sealed class AttendanceRow
{
    public DateOnly TrainingDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Remark { get; set; }
}
