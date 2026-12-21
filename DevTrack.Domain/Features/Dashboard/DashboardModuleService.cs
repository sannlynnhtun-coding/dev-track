using DevTrack.Shared;

namespace DevTrack.Features.TrainingManagement.Dashboard;

/// <summary>
/// Dashboard workflow:
/// 1. GetDashboard
/// 2. GetDashboardReport
/// </summary>
public sealed class DashboardModuleService(
    GetDashboardAction getDashboard,
    GetDashboardReportAction getDashboardReport)
{
    public async Task<Result<DashboardResponse>> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        return await getDashboard.ExecuteAsync(cancellationToken);
    }

    public async Task<Result<List<BatchSummaryModel>>> GetDashboardReportAsync(
        CancellationToken cancellationToken = default)
    {
        return await getDashboardReport.ExecuteAsync(cancellationToken);
    }
}
