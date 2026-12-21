using DevTrack.Shared;

namespace DevTrack.Features.TrainingManagement.Batches;

/// <summary>
/// Batches workflow:
/// 1. GetBatches
/// 2. CreateBatch
/// 3. GetBatch
/// 4. GetBatchDevelopers
/// 5. UpdateAssignments
/// </summary>
public sealed class BatchesModuleService(
    GetBatchesAction getBatches,
    CreateBatchAction createBatch,
    GetBatchAction getBatch,
    GetBatchDevelopersAction getBatchDevelopers,
    UpdateAssignmentsAction updateAssignments)
{
    public async Task<PagedResult<BatchResponse>> GetBatchesAsync(
        PaginationRequest request,
        CancellationToken cancellationToken = default)
    {
        return await getBatches.ExecuteAsync(request, cancellationToken);
    }

    public async Task<Result<BatchResponse>> CreateBatchAsync(
        BatchRequest request,
        CancellationToken cancellationToken = default)
    {
        return await createBatch.ExecuteAsync(request, cancellationToken);
    }

    public async Task<Result<BatchResponse>> GetBatchAsync(int id, CancellationToken cancellationToken = default)
    {
        return await getBatch.ExecuteAsync(id, cancellationToken);
    }

    public async Task<Result<List<BatchAssignmentModel>>> GetBatchDevelopersAsync(
        int batchId,
        CancellationToken cancellationToken = default)
    {
        return await getBatchDevelopers.ExecuteAsync(batchId, cancellationToken);
    }

    public async Task<Result> UpdateAssignmentsAsync(
        int batchId,
        List<int> selectedDeveloperIds,
        CancellationToken cancellationToken = default)
    {
        return await updateAssignments.ExecuteAsync(batchId, selectedDeveloperIds, cancellationToken);
    }
}
