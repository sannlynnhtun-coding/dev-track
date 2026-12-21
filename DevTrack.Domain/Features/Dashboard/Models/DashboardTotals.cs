namespace DevTrack.Features.TrainingManagement.Dashboard;

internal sealed class DashboardTotals
{
    public int TotalBatches { get; set; }
    public int TotalDevelopers { get; set; }
    public int ActiveBatches { get; set; }
    public decimal OverallAttendanceRate { get; set; }
}
