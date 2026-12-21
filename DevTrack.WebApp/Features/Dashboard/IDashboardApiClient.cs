using DevTrack.Features.TrainingManagement.Dashboard;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Dashboard;

public interface IDashboardApiClient
{
    Task<Result<DashboardResponse>> GetDashboardDataAsync(CancellationToken cancellationToken = default);

    Task<Result<List<BatchSummaryModel>>> GetDashboardReportAsync(CancellationToken cancellationToken = default);
}
