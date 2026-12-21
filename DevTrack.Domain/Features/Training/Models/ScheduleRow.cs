namespace DevTrack.Features.TrainingManagement.Training;

internal sealed class ScheduleRow
{
    public int Id { get; set; }
    public int BatchId { get; set; }
    public DateOnly TrainingDate { get; set; }
    public string DayType { get; set; } = string.Empty;
    public bool IsAttendanceRequired { get; set; }
    public string? AssignmentTitle { get; set; }
    public DateOnly? AssignmentDueDate { get; set; }
    public string? Remark { get; set; }
    public bool IsAttendanceMarked { get; set; }
}
