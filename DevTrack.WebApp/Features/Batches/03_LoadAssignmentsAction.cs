using DevTrack.Features.TrainingManagement.Batches;
using DevTrack.Shared;
using DevTrack.WebApp.Shared;

namespace DevTrack.WebApp.Features.Batches;

public sealed class LoadAssignmentsAction(IBatchApiClient batchApi, ILogger<LoadAssignmentsAction> logger)
{
    public sealed record Request(int BatchId);
    public sealed record Response(BatchResponse Batch, List<BatchAssignmentModel> Developers);

    public async Task<Result<Response>> ExecuteAsync(Request request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => LoadAssignmentsAction started.");
        try
        {
            if (request is null)
            {
                logger.LogWarning("ExecuteAsync => A request is required.");
                return Result<Response>.Failure("A request is required.");
            }

            var batch = await batchApi.GetBatchByIdAsync(request.BatchId, cancellationToken);
            if (batch.IsFailure)
            {
                logger.LogWarning("ExecuteAsync => Batch lookup rejected. Reason={Reason}", batch.Message);
                return Result<Response>.Failure(batch.Message, ScreenErrors.NotFound);
            }

            var developers = await batchApi.GetBatchDevelopersAsync(request.BatchId, cancellationToken);
            if (developers.IsFailure)
            {
                logger.LogWarning("ExecuteAsync => Assignment roster rejected. Reason={Reason}", developers.Message);
                return Result<Response>.Failure(developers.Message);
            }

            logger.LogInformation("ExecuteAsync => Assignment form loaded. BatchId={BatchId}", request.BatchId);
            return Result<Response>.Success(new Response(batch.Data!, developers.Data!));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => LoadAssignmentsAction failed.");
            return Result<Response>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
