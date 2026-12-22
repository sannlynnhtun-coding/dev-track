using DevTrack.Shared;
using DevTrack.Features.TrainingManagement.Leaves;

namespace DevTrack.Features.TrainingManagement.Leaves;

/// <summary>
/// Leaves workflow:
/// 1. GetLeaves
/// 2. RequestLeave
/// 3. ReviewLeave
/// </summary>
public sealed class LeavesModuleService(
    GetLeavesAction getLeaves,
    RequestLeaveAction requestLeave,
    ReviewLeaveAction reviewLeave)
{
    public async Task<Result<LeavePage>> GetLeavesAsync(int batchId, CancellationToken cancellationToken = default)
    {
        return await getLeaves.ExecuteAsync(batchId, cancellationToken);
    }

    public async Task<Result> RequestLeaveAsync(LeaveRequest request, CancellationToken cancellationToken = default)
    {
        return await requestLeave.ExecuteAsync(request, cancellationToken);
    }

    public async Task<Result> ReviewLeaveAsync(LeaveReviewRequest request, int reviewerId, CancellationToken cancellationToken = default)
    {
        return await reviewLeave.ExecuteAsync(request, reviewerId, cancellationToken);
    }
}
