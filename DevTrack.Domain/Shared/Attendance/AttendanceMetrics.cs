namespace DevTrack.Domain.Shared.Attendance;

internal sealed class AttendanceMetrics
{
    private const int DefaultEligiblePercent = 80;
    private const decimal WarningPercent = 70;

    public int PresentDays { get; private init; }
    public int AbsentDays { get; private init; }
    public int LeaveDays { get; private init; }
    public int LateDays { get; private init; }
    public decimal AttendancePercent { get; private init; }
    public string Status { get; private init; } = "Not Eligible";

    public static AttendanceMetrics Calculate(AttendanceCounts counts, int? minAttendancePercent)
    {
        var percent = counts.TotalClasses > 0 ? (decimal)counts.PresentDays * 100 / counts.TotalClasses : 0;
        return new AttendanceMetrics
        {
            PresentDays = counts.PresentDays,
            AbsentDays = counts.AbsentDays,
            LeaveDays = counts.LeaveDays,
            LateDays = counts.LateDays,
            AttendancePercent = Math.Round(percent, 2),
            Status = GetStatus(percent, minAttendancePercent ?? DefaultEligiblePercent)
        };
    }

    private static string GetStatus(decimal percent, int eligiblePercent)
    {
        if (percent >= eligiblePercent)
        {
            return "Eligible";
        }

        return percent >= WarningPercent ? "Warning" : "Not Eligible";
    }
}
