using DevTrack.Features.TrainingManagement.Assignments;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Assignments;

public sealed class ReviewAssignmentAction(AssignmentsApiClient api, ILogger<ReviewAssignmentAction> logger)
{
    public async Task<Result> ExecuteAsync(AssignmentReviewRequest request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => ReviewAssignment started.");
        try
        {
            var result = await api.ReviewAssignmentAsync(request, cancellationToken);
            logger.LogInformation("ExecuteAsync => ReviewAssignment completed. IsSuccess={IsSuccess}", result.IsSuccess);
            return result;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => ReviewAssignment failed.");
            return Result.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
