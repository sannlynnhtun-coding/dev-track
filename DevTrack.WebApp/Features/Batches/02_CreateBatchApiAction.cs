using DevTrack.Features.TrainingManagement.Batches;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Batches;

public sealed class CreateBatchApiAction(IBatchApiClient api, ILogger<CreateBatchApiAction> logger)
{
    public async Task<Result<BatchResponse>> ExecuteAsync(BatchRequest request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => CreateBatchApiAction started.");
        try
        {
            if (request is null)
            {
                logger.LogWarning("ExecuteAsync => Invalid request.");
                return Result<BatchResponse>.Failure("A request is required.");
            }

            var result = await api.CreateBatchAsync(request, cancellationToken);
            if (result.IsFailure)
            {
                logger.LogWarning("ExecuteAsync => CreateBatchApiAction rejected. Reason={Reason}", result.Message);
                return result;
            }

            logger.LogInformation("ExecuteAsync => CreateBatchApiAction completed.");
            return result;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => CreateBatchApiAction failed.");
            return Result<BatchResponse>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
