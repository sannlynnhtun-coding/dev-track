using DevTrack.WebApp.Shared.Http;
using DevTrack.Features.TrainingManagement.Leaves;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Leaves;

public sealed class LeavesApiClient(IHttpClientFactory factory, ILogger<LeavesApiClient> logger)
    : ApiClientBase(factory, logger)
{
    public async Task<Result<LeavePage>> GetLeavesAsync(int batchId, CancellationToken cancellationToken)
    {
        return await GetAsync<Result<LeavePage>>($"/api/leaves?batchId={batchId}", Result<LeavePage>.Failure, cancellationToken);
    }

    public async Task<Result> RequestLeaveAsync(LeaveRequest request, CancellationToken cancellationToken)
    {
        return await PostAsync<LeaveRequest, Result>("/api/leaves/request", request, Result.Failure, cancellationToken);
    }

    public async Task<Result> ReviewLeaveAsync(LeaveReviewRequest request, CancellationToken cancellationToken)
    {
        return await PostAsync<LeaveReviewRequest, Result>("/api/leaves/review", request, Result.Failure, cancellationToken);
    }
}
