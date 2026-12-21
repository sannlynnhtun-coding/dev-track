using DevTrack.Domain.Shared.Attendance;

namespace DevTrack.Features.TrainingManagement.Training;

internal sealed class AttendanceSummaryRow
{
    public int DeveloperId { get; set; }
    public string FullName { get; set; } = "";
    public string? DeveloperCode { get; set; }
    public int TotalClasses { get; set; }
    public int PresentDays { get; set; }
    public int AbsentDays { get; set; }
    public int LeaveDays { get; set; }
    public int MinAttendancePercent { get; set; }

    public AttendanceSummaryResponse ToResponse()
    {
        var counts = new AttendanceCounts
        {
            PresentDays = PresentDays, AbsentDays = AbsentDays, LeaveDays = LeaveDays, TotalClasses = TotalClasses
        };
        var metrics = AttendanceMetrics.Calculate(counts, MinAttendancePercent);
        return new AttendanceSummaryResponse
        {
            DeveloperId = DeveloperId,
            FullName = FullName,
            DeveloperCode = DeveloperCode,
            TotalClasses = TotalClasses,
            PresentDays = PresentDays,
            AbsentDays = AbsentDays,
            LeaveDays = LeaveDays,
            AttendancePercent = metrics.AttendancePercent,
            Status = metrics.Status
        };
    }
}
