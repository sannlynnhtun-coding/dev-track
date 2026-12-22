using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Training;

public sealed class MarkAttendanceAction(DbConnectionFactory connections, ILogger<MarkAttendanceAction> logger)
{
    private const int MaximumRemarkLength = 500;

    public async Task<Result> ExecuteAsync(BulkAttendanceRequest request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => MarkAttendance started.");
        try
        {
            if (request is null)
            {
                logger.LogWarning("ExecuteAsync => Attendance request is required.");
                return Result.Failure("An attendance request is required.");
            }
            await using var connection = connections.CreateConnection();
            await connection.OpenAsync(cancellationToken);
            await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
            var dateState = await connection.QuerySingleAsync<AttendanceDateState>(new CommandDefinition(
                DatabaseQueries.Get("CheckAttendanceDate"), new { request.BatchId, TrainingDate = request.TrainingDate.ToDateTime(TimeOnly.MinValue) },
                transaction: transaction, cancellationToken: cancellationToken));
            if (dateState != AttendanceDateState.Required)
            {
                var reason = dateState == AttendanceDateState.Missing ? "Date not found in calendar." : "Attendance can only be marked on class days.";
                logger.LogWarning("ExecuteAsync => Attendance rejected. Reason={Reason}", reason);
                return Result.Failure(reason);
            }

            if (request.Markings is not { Count: > 0 } || request.Markings.Any(item => item is null ||
                item.Status is not ("Present" or "Absent" or "Leave" or "Late") || item.Remark?.Length > MaximumRemarkLength))
            {
                const string reason = "Submit at least one marking and use a valid attendance status.";
                logger.LogWarning("ExecuteAsync => Attendance rejected. Reason={Reason}", reason);
                return Result.Failure(reason);
            }

            var roster = (await connection.QueryAsync<int>(new CommandDefinition(
                "SELECT DeveloperId FROM TblBatchDevelopers WHERE BatchId = @BatchId;",
                new { request.BatchId }, transaction, cancellationToken: cancellationToken))).ToHashSet();
            var submittedIds = request.Markings.Select(mark => mark.DeveloperId).ToHashSet();
            if (submittedIds.Count != request.Markings.Count || !roster.SetEquals(submittedIds))
            {
                const string reason = "Submit exactly one mark for each developer assigned to the batch.";
                logger.LogWarning("ExecuteAsync => Attendance rejected. Reason={Reason}", reason);
                return Result.Failure(reason);
            }

            // The write transaction serializes roster checks and replacement across connections.
            var parameters = new { request.BatchId, TrainingDate = request.TrainingDate.ToString("yyyy-MM-dd"), DeveloperIds = submittedIds.ToArray() };
            await connection.ExecuteAsync(new CommandDefinition(
                "DELETE FROM TblAttendanceRecords WHERE BatchId = @BatchId AND TrainingDate = @TrainingDate AND DeveloperId NOT IN @DeveloperIds;",
                parameters, transaction, cancellationToken: cancellationToken));
            foreach (var mark in request.Markings)
            {
                await connection.ExecuteAsync(new CommandDefinition(
                    DatabaseQueries.Get("SaveAttendance"),
                    new { request.BatchId, parameters.TrainingDate, mark.DeveloperId, mark.Status, mark.Remark },
                    transaction, cancellationToken: cancellationToken));
            }
            await transaction.CommitAsync(cancellationToken);

            logger.LogInformation("ExecuteAsync => Attendance marked. BatchId={BatchId}, Date={Date}", request.BatchId, request.TrainingDate);
            return Result.Success("Attendance marked successfully.");
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => MarkAttendance failed.");
            return Result.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
