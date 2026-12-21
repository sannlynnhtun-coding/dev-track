using DevTrack.Features.TrainingManagement.Training;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Training;

public sealed class MarkAttendanceApiAction(ITrainingApiClient api, ILogger<MarkAttendanceApiAction> logger)
{
    public async Task<Result> ExecuteAsync(BulkAttendanceRequest request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => MarkAttendanceApiAction started.");
        try
        {
            if (request is null)
            {
                logger.LogWarning("ExecuteAsync => Invalid request.");
                return Result.Failure("A request is required.");
            }

            var result = await api.MarkBulkAttendanceAsync(request, cancellationToken);
            if (result.IsFailure)
            {
                logger.LogWarning("ExecuteAsync => MarkAttendanceApiAction rejected. Reason={Reason}", result.Message);
                return result;
            }

            logger.LogInformation("ExecuteAsync => MarkAttendanceApiAction completed.");
            return result;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => MarkAttendanceApiAction failed.");
            return Result.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
