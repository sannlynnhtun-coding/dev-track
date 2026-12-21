namespace DevTrack.Domain.Shared.Attendance;

internal sealed class AttendanceCounts
{
    public int TotalClasses { get; set; }
    public int PresentDays { get; set; }
    public int AbsentDays { get; set; }
    public int LeaveDays { get; set; }
    public int LateDays { get; set; }
}
