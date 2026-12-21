using DevTrack.Features.TrainingManagement.Batches;
using DevTrack.Features.TrainingManagement.Training;
using DevTrack.Shared;
using DevTrack.WebApp.Features.Batches;
using DevTrack.WebApp.Shared;

namespace DevTrack.WebApp.Features.Training;

public sealed class LoadAttendanceFormAction(ITrainingApiClient trainingApi, IBatchApiClient batchApi, ILogger<LoadAttendanceFormAction> logger)
{
    public sealed record Request(int BatchId, string? Date);
    public sealed record Response(BatchResponse Batch, List<DateOnly> ClassDays, DateOnly Date, BulkAttendanceRequest Form);

    public async Task<Result<Response>> ExecuteAsync(Request request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => LoadAttendanceFormAction started.");
        try
        {
            if (request is null)
            {
                logger.LogWarning("ExecuteAsync => A request is required.");
                return Result<Response>.Failure("A request is required.");
            }

            var date = DateOnly.FromDateTime(DateTime.Today);
            if (!string.IsNullOrEmpty(request.Date) && !DateOnly.TryParse(request.Date, out date))
            {
                logger.LogWarning("ExecuteAsync => Invalid attendance date.");
                return Result<Response>.Failure("Choose a valid attendance date.");
            }

            var batch = await batchApi.GetBatchByIdAsync(request.BatchId, cancellationToken);
            if (batch.IsFailure)
            {
                logger.LogWarning("ExecuteAsync => Batch lookup rejected. Reason={Reason}", batch.Message);
                return Result<Response>.Failure(batch.Message, ScreenErrors.NotFound);
            }

            var classDays = await trainingApi.GetClassDaysAsync(request.BatchId, cancellationToken);
            if (classDays.IsFailure)
            {
                logger.LogWarning("ExecuteAsync => Class days rejected. Reason={Reason}", classDays.Message);
                return Result<Response>.Failure(classDays.Message);
            }

            var form = await trainingApi.GetAttendanceForDateAsync(request.BatchId, date, cancellationToken);
            if (form.IsFailure)
            {
                logger.LogWarning("ExecuteAsync => Attendance form rejected. Reason={Reason}", form.Message);
                return Result<Response>.Failure(form.Message);
            }

            logger.LogInformation("ExecuteAsync => Attendance form loaded. BatchId={BatchId}, Date={Date}", request.BatchId, date);
            return Result<Response>.Success(new Response(batch.Data!, classDays.Data!, date, form.Data!));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => LoadAttendanceFormAction failed.");
            return Result<Response>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
