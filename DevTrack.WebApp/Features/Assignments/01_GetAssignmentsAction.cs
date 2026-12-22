using DevTrack.Features.TrainingManagement.Assignments;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Assignments;

public sealed class GetAssignmentsAction(AssignmentsApiClient api, ILogger<GetAssignmentsAction> logger)
{
    public async Task<Result<AssignmentPage>> ExecuteAsync(int batchId, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => GetAssignments started.");
        try
        {
            var result = await api.GetAssignmentsAsync(batchId, cancellationToken);
            logger.LogInformation("ExecuteAsync => GetAssignments completed. IsSuccess={IsSuccess}", result.IsSuccess);
            return result;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => GetAssignments failed.");
            return Result<AssignmentPage>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
