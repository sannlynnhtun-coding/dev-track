using DevTrack.Features.TrainingManagement.Batches;
using DevTrack.Features.TrainingManagement.Training;
using DevTrack.Shared;
using DevTrack.WebApp.Features.Batches;
using DevTrack.WebApp.Shared;

namespace DevTrack.WebApp.Features.Training;

public sealed class LoadScheduleAction(ITrainingApiClient trainingApi, IBatchApiClient batchApi, ILogger<LoadScheduleAction> logger)
{
    public sealed record Request(int BatchId, int PageNumber);
    public sealed record Response(BatchResponse Batch, PagedResult<TrainingCalendarResponse> Schedule);

    public async Task<Result<Response>> ExecuteAsync(Request request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => LoadScheduleAction started.");
        try
        {
            if (request is null)
            {
                logger.LogWarning("ExecuteAsync => A request is required.");
                return Result<Response>.Failure("A request is required.");
            }

            if (request.PageNumber < 1)
            {
                logger.LogWarning("ExecuteAsync => Invalid page number.");
                return Result<Response>.Failure("Choose a positive page number.");
            }

            var schedule = await trainingApi.GetScheduleAsync(request.BatchId,
                new PaginationRequest { PageNumber = request.PageNumber, PageSize = 10 }, cancellationToken);
            if (schedule.IsFailure)
            {
                logger.LogWarning("ExecuteAsync => Schedule rejected. Reason={Reason}", schedule.Message);
                return Result<Response>.Failure(schedule.Message);
            }

            var batch = await batchApi.GetBatchByIdAsync(request.BatchId, cancellationToken);
            if (batch.IsFailure)
            {
                logger.LogWarning("ExecuteAsync => Batch lookup rejected. Reason={Reason}", batch.Message);
                return Result<Response>.Failure(batch.Message, ScreenErrors.NotFound);
            }

            logger.LogInformation("ExecuteAsync => Schedule page loaded. BatchId={BatchId}", request.BatchId);
            return Result<Response>.Success(new Response(batch.Data!, schedule));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => LoadScheduleAction failed.");
            return Result<Response>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
