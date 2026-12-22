using DevTrack.Features.TrainingManagement.Assignments;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Assignments;

public sealed class SubmitAssignmentAction(AssignmentsApiClient api, ILogger<SubmitAssignmentAction> logger)
{
    public async Task<Result> ExecuteAsync(AssignmentRequest request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => SubmitAssignment started.");
        try
        {
            var result = await api.SubmitAssignmentAsync(request, cancellationToken);
            logger.LogInformation("ExecuteAsync => SubmitAssignment completed. IsSuccess={IsSuccess}", result.IsSuccess);
            return result;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => SubmitAssignment failed.");
            return Result.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
