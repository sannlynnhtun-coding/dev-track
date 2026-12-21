using DevTrack.Features.TrainingManagement.Batches;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Batches;

public sealed class UpdateAssignmentsApiAction(IBatchApiClient api, ILogger<UpdateAssignmentsApiAction> logger)
{
    public async Task<Result> ExecuteAsync(int id, List<int> selectedDeveloperIds, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => UpdateAssignmentsApiAction started.");
        try
        {
            if (selectedDeveloperIds is null)
            {
                logger.LogWarning("ExecuteAsync => Invalid request.");
                return Result.Failure("Choose developers to assign.");
            }

            var result = await api.UpdateBatchAssignmentsAsync(id, selectedDeveloperIds, cancellationToken);
            if (result.IsFailure)
            {
                logger.LogWarning("ExecuteAsync => UpdateAssignmentsApiAction rejected. Reason={Reason}", result.Message);
                return result;
            }

            logger.LogInformation("ExecuteAsync => UpdateAssignmentsApiAction completed.");
            return result;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => UpdateAssignmentsApiAction failed.");
            return Result.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
