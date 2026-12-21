using System.Data;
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
            var dateState = await connection.QuerySingleAsync<AttendanceDateState>(new CommandDefinition(
                "dbo.CheckAttendanceDate", new { request.BatchId, TrainingDate = request.TrainingDate.ToDateTime(TimeOnly.MinValue) },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));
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

            var error = await connection.QuerySingleOrDefaultAsync<string>(new CommandDefinition(
                "dbo.MarkAttendance", new { request.BatchId, TrainingDate = request.TrainingDate.ToDateTime(TimeOnly.MinValue),
                    Markings = System.Text.Json.JsonSerializer.Serialize(request.Markings) },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));
            if (error is not null)
            {
                logger.LogWarning("ExecuteAsync => Attendance rejected. Reason={Reason}", error);
                return Result.Failure(error);
            }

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
