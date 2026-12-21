using DevTrack.WebApp.Shared.Http;
using DevTrack.Features.TrainingManagement.Dashboard;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Dashboard;

public class DashboardApiClient : ApiClientBase, IDashboardApiClient
{
    public DashboardApiClient(IHttpClientFactory httpClientFactory, ILogger<DashboardApiClient> logger)
        : base(httpClientFactory, logger)
    {
    }

    public async Task<Result<DashboardResponse>> GetDashboardDataAsync(CancellationToken cancellationToken = default)
    {
        return await GetAsync<Result<DashboardResponse>>("/api/dashboard", Result<DashboardResponse>.Failure, cancellationToken);
    }

    public async Task<Result<List<BatchSummaryModel>>> GetDashboardReportAsync(CancellationToken cancellationToken = default)
    {
        return await GetAsync<Result<List<BatchSummaryModel>>>("/api/dashboard/report", Result<List<BatchSummaryModel>>.Failure, cancellationToken);
    }
}
