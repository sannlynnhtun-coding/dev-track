using DevTrack.Features.TrainingManagement.Batches;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Batches;

public interface IBatchApiClient
{
    Task<PagedResult<BatchResponse>> GetBatchesAsync(PaginationRequest request, CancellationToken cancellationToken = default);

    Task<Result<BatchResponse>> GetBatchByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<BatchResponse>> CreateBatchAsync(BatchRequest request, CancellationToken cancellationToken = default);

    Task<Result<List<BatchAssignmentModel>>> GetBatchDevelopersAsync(int id, CancellationToken cancellationToken = default);

    Task<Result> UpdateBatchAssignmentsAsync(int id, List<int> selectedDeveloperIds, CancellationToken cancellationToken = default);
}
