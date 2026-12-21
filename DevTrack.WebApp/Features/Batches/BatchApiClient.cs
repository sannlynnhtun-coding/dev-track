using DevTrack.WebApp.Shared.Http;
using DevTrack.Features.TrainingManagement.Batches;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Batches;

public class BatchApiClient : ApiClientBase, IBatchApiClient
{
    public BatchApiClient(IHttpClientFactory httpClientFactory, ILogger<BatchApiClient> logger)
        : base(httpClientFactory, logger)
    {
    }

    public async Task<PagedResult<BatchResponse>> GetBatchesAsync(PaginationRequest request, CancellationToken cancellationToken = default)
    {
        return await GetAsync<PagedResult<BatchResponse>>(WithPagination("/api/batches", request), PagedResult<BatchResponse>.Failure, cancellationToken);
    }

    public async Task<Result<BatchResponse>> GetBatchByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await GetAsync<Result<BatchResponse>>($"/api/batches/{id}", Result<BatchResponse>.Failure, cancellationToken);
    }

    public async Task<Result<BatchResponse>> CreateBatchAsync(BatchRequest request, CancellationToken cancellationToken = default)
    {
        return await PostAsync<BatchRequest, Result<BatchResponse>>("/api/batches", request, Result<BatchResponse>.Failure, cancellationToken);
    }

    public async Task<Result<List<BatchAssignmentModel>>> GetBatchDevelopersAsync(int id, CancellationToken cancellationToken = default)
    {
        return await GetAsync<Result<List<BatchAssignmentModel>>>($"/api/batches/{id}/developers", Result<List<BatchAssignmentModel>>.Failure, cancellationToken);
    }

    public async Task<Result> UpdateBatchAssignmentsAsync(int id, List<int> selectedDeveloperIds, CancellationToken cancellationToken = default)
    {
        return await PostAsync<List<int>, Result>($"/api/batches/{id}/assignments", selectedDeveloperIds, Result.Failure, cancellationToken);
    }
}
