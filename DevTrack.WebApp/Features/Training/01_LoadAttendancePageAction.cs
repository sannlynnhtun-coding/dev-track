using DevTrack.Features.TrainingManagement.Batches;
using DevTrack.Features.TrainingManagement.Training;
using DevTrack.Shared;
using DevTrack.WebApp.Features.Batches;

namespace DevTrack.WebApp.Features.Training;

public sealed class LoadAttendancePageAction(ITrainingApiClient trainingApi, IBatchApiClient batchApi, ILogger<LoadAttendancePageAction> logger)
{
    public sealed record Request(int? BatchId, int PageNumber);
    public sealed record Response(List<BatchResponse> Batches, PagedResult<AttendanceSummaryResponse>? Summary);

    public async Task<Result<Response>> ExecuteAsync(Request request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => LoadAttendancePageAction started.");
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

            var batches = await batchApi.GetBatchesAsync(new PaginationRequest { PageSize = 100 }, cancellationToken);
            if (batches.IsFailure)
            {
                logger.LogWarning("ExecuteAsync => Batch list rejected. Reason={Reason}", batches.Message);
                return Result<Response>.Failure(batches.Message);
            }

            if (request.BatchId is null)
            {
                logger.LogInformation("ExecuteAsync => Attendance page loaded without a selected batch.");
                return Result<Response>.Success(new Response(batches.Data, null));
            }

            var summary = await trainingApi.GetAttendanceSummaryAsync(request.BatchId.Value,
                new PaginationRequest { PageNumber = request.PageNumber }, cancellationToken);
            if (summary.IsFailure)
            {
                logger.LogWarning("ExecuteAsync => Attendance summary rejected. Reason={Reason}", summary.Message);
                return Result<Response>.Failure(summary.Message);
            }

            logger.LogInformation("ExecuteAsync => Attendance page loaded. BatchId={BatchId}", request.BatchId);
            return Result<Response>.Success(new Response(batches.Data, summary));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => LoadAttendancePageAction failed.");
            return Result<Response>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
