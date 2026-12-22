using DevTrack.Features.TrainingManagement.Leaves;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Leaves;

public sealed class RequestLeaveAction(LeavesApiClient api, ILogger<RequestLeaveAction> logger)
{
    public async Task<Result> ExecuteAsync(LeaveRequest request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => RequestLeave started.");
        try
        {
            var result = await api.RequestLeaveAsync(request, cancellationToken);
            logger.LogInformation("ExecuteAsync => RequestLeave completed. IsSuccess={IsSuccess}", result.IsSuccess);
            return result;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => RequestLeave failed.");
            return Result.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
