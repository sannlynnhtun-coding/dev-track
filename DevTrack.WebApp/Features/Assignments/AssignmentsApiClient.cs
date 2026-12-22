using DevTrack.WebApp.Shared.Http;
using DevTrack.Features.TrainingManagement.Assignments;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Assignments;

public sealed class AssignmentsApiClient(IHttpClientFactory factory, ILogger<AssignmentsApiClient> logger)
    : ApiClientBase(factory, logger)
{
    public async Task<Result<AssignmentPage>> GetAssignmentsAsync(int batchId, CancellationToken cancellationToken)
    {
        return await GetAsync<Result<AssignmentPage>>($"/api/assignments?batchId={batchId}", Result<AssignmentPage>.Failure, cancellationToken);
    }

    public async Task<Result> SubmitAssignmentAsync(AssignmentRequest request, CancellationToken cancellationToken)
    {
        return await PostAsync<AssignmentRequest, Result>("/api/assignments/submit", request, Result.Failure, cancellationToken);
    }

    public async Task<Result> ReviewAssignmentAsync(AssignmentReviewRequest request, CancellationToken cancellationToken)
    {
        return await PostAsync<AssignmentReviewRequest, Result>("/api/assignments/review", request, Result.Failure, cancellationToken);
    }
}
