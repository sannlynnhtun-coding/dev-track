using DevTrack.Features.TrainingManagement.Dashboard;
using DevTrack.Shared;
using DevTrack.WebApp.Shared.Export;

namespace DevTrack.WebApp.Features.Dashboard;

/// <summary>
/// Dashboard workflow:
/// 1. GetDashboardData
/// 2. DownloadDashboard
/// </summary>
public sealed class DashboardModuleService(
    GetDashboardApiAction getDashboard,
    DownloadDashboardAction downloadDashboard)
{
    public async Task<Result<DashboardResponse>> GetDashboardDataAsync(CancellationToken cancellationToken = default)
    {
        return await getDashboard.ExecuteAsync(cancellationToken);
    }

    public async Task<Result<ReportFile>> DownloadDashboardAsync(CancellationToken cancellationToken = default)
    {
        return await downloadDashboard.ExecuteAsync(cancellationToken);
    }
}
