using DevTrack.Shared;
using DevTrack.Features.TrainingManagement.Assignments;

namespace DevTrack.Features.TrainingManagement.Assignments;

/// <summary>
/// Assignments workflow:
/// 1. GetAssignments
/// 2. SubmitAssignment
/// 3. ReviewAssignment
/// </summary>
public sealed class AssignmentsModuleService(
    GetAssignmentsAction getAssignments,
    SubmitAssignmentAction submitAssignment,
    ReviewAssignmentAction reviewAssignment)
{
    public async Task<Result<AssignmentPage>> GetAssignmentsAsync(int batchId, CancellationToken cancellationToken = default)
    {
        return await getAssignments.ExecuteAsync(batchId, cancellationToken);
    }

    public async Task<Result> SubmitAssignmentAsync(AssignmentRequest request, CancellationToken cancellationToken = default)
    {
        return await submitAssignment.ExecuteAsync(request, cancellationToken);
    }

    public async Task<Result> ReviewAssignmentAsync(AssignmentReviewRequest request, CancellationToken cancellationToken = default)
    {
        return await reviewAssignment.ExecuteAsync(request, cancellationToken);
    }
}
