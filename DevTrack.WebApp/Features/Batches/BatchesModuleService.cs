using DevTrack.Features.TrainingManagement.Batches;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Batches;

/// <summary>
/// Batches workflow:
/// 1. GetBatches
/// 2. CreateBatch
/// 3. GetAssignments
/// 4. UpdateBatchAssignments
/// </summary>
public sealed class BatchesModuleService(
    GetBatchesApiAction getBatches,
    CreateBatchApiAction createBatch,
    LoadAssignmentsAction loadAssignments,
    UpdateAssignmentsApiAction updateAssignments)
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

    public async Task<Result<LoadAssignmentsAction.Response>> GetAssignmentsAsync(
        LoadAssignmentsAction.Request request,
        CancellationToken cancellationToken = default)
    {
        return await loadAssignments.ExecuteAsync(request, cancellationToken);
    }

    public async Task<Result> UpdateBatchAssignmentsAsync(
        int id,
        List<int> selectedDeveloperIds,
        CancellationToken cancellationToken = default)
    {
        return await updateAssignments.ExecuteAsync(id, selectedDeveloperIds, cancellationToken);
    }
}
