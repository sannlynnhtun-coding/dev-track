using DevTrack.Database.Entities;
using DevTrack.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Batches;

public sealed class GetBatchAction(DevTrackDbContext db, ILogger<GetBatchAction> logger)
{
    public async Task<Result<BatchResponse>> ExecuteAsync(int id, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => GetBatch started.");
        try
        {
            var batch = await db.TblBatches.AsNoTracking().FirstOrDefaultAsync(batch => batch.Id == id, cancellationToken);
            if (batch is null)
            {
                logger.LogWarning("ExecuteAsync => Batch not found. BatchId={BatchId}", id);
                return Result<BatchResponse>.Failure("Batch not found.");
            }

            logger.LogInformation("ExecuteAsync => Batch loaded. BatchId={BatchId}", id);
            return Result<BatchResponse>.Success(new BatchResponse
            {
                Id = batch.Id,
                BatchName = batch.BatchName,
                MentorName = batch.MentorName,
                StartDate = batch.StartDate,
                EndDate = batch.EndDate,
                TrainingMonths = batch.TrainingMonths
            });
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => GetBatch failed.");
            return Result<BatchResponse>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
