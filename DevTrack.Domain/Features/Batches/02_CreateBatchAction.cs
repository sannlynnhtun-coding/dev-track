using DevTrack.Database.Entities;
using DevTrack.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Batches;

public sealed class CreateBatchAction(DevTrackDbContext db, ILogger<CreateBatchAction> logger)
{
    private const int MaximumNameLength = 150;

    public async Task<Result<BatchResponse>> ExecuteAsync(
        BatchRequest request,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => CreateBatch started.");
        try
        {
            if (request is null || string.IsNullOrWhiteSpace(request.BatchName))
            {
                logger.LogWarning("ExecuteAsync => Batch name is required.");
                return Result<BatchResponse>.Failure("Batch name is required.");
            }

            if (request.SelectedDays is null || request.SelectedDays.Any(day => !Enum.IsDefined(day))
                || request.EndDate < request.StartDate || request.BatchName.Length > MaximumNameLength || request.MentorName?.Length > MaximumNameLength)
            {
                logger.LogWarning("ExecuteAsync => Invalid batch details.");
                return Result<BatchResponse>.Failure("Choose a valid date range and batch details.");
            }

            var batch = new TblBatches
            {
                BatchName = request.BatchName,
                MentorName = request.MentorName,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                TrainingMonths = request.TrainingMonths,
                DaysPerWeek = request.DaysPerWeek,
                MinAttendancePercent = request.MinAttendancePercent,
                MonthlyLeaveAllowed = request.MonthlyLeaveAllowed,
                CreatedAt = DateTime.UtcNow
            };
            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
            db.TblBatches.Add(batch);
            await db.SaveChangesAsync(cancellationToken);

            for (var day = batch.StartDate.DayNumber; day <= batch.EndDate.DayNumber; day++)
            {
                var date = DateOnly.FromDayNumber(day);
                var isClassDay = request.SelectedDays.Contains(date.DayOfWeek);
                db.TblTrainingCalendar.Add(new TblTrainingCalendar
                {
                    BatchId = batch.Id,
                    TrainingDate = date,
                    DayType = isClassDay ? "Class Day" : "Holiday",
                    Remark = isClassDay ? "Regular Training Session" : "Weekend/Holiday",
                    IsAttendanceRequired = isClassDay
                });
            }

            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            logger.LogInformation("ExecuteAsync => Batch created. BatchId={BatchId}", batch.Id);
            return Result<BatchResponse>.Success(new BatchResponse
            {
                Id = batch.Id,
                BatchName = batch.BatchName,
                MentorName = batch.MentorName,
                StartDate = batch.StartDate,
                EndDate = batch.EndDate,
                TrainingMonths = batch.TrainingMonths
            }, "Batch created successfully.");
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => CreateBatch failed.");
            return Result<BatchResponse>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
