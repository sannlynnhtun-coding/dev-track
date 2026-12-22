using DevTrack.Features.TrainingManagement.Leaves;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Leaves;

public sealed class ReviewLeaveAction(LeavesApiClient api, ILogger<ReviewLeaveAction> logger)
{
    public async Task<Result> ExecuteAsync(LeaveReviewRequest request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => ReviewLeave started.");
        try
        {
            var result = await api.ReviewLeaveAsync(request, cancellationToken);
            logger.LogInformation("ExecuteAsync => ReviewLeave completed. IsSuccess={IsSuccess}", result.IsSuccess);
            return result;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => ReviewLeave failed.");
            return Result.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
