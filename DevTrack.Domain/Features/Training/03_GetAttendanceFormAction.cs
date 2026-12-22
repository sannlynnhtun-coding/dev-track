using System.Data;
using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Training;

public sealed class GetAttendanceFormAction(DbConnectionFactory connections, ILogger<GetAttendanceFormAction> logger)
{
    public async Task<Result<BulkAttendanceRequest>> ExecuteAsync(
        int batchId,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => GetAttendanceForm started.");
        try
        {
            await using var connection = connections.CreateConnection();
            var dateState = await connection.QuerySingleAsync<AttendanceDateState>(new CommandDefinition(
                DatabaseQueries.Get("CheckAttendanceDate"), new { BatchId = batchId, TrainingDate = date.ToDateTime(TimeOnly.MinValue) },
                commandType: CommandType.Text, cancellationToken: cancellationToken));
            if (dateState == AttendanceDateState.Missing)
            {
                logger.LogWarning("ExecuteAsync => Attendance date not found.");
                return Result<BulkAttendanceRequest>.Failure("Date not found in calendar.");
            }

            var rows = (await connection.QueryAsync<AttendanceFormRow>(new CommandDefinition(
                DatabaseQueries.Get("GetAttendanceForm"), new { BatchId = batchId, TrainingDate = date.ToDateTime(TimeOnly.MinValue) },
                commandType: CommandType.Text, cancellationToken: cancellationToken))).Select(row => new AttendanceMarkingModel
                {
                    DeveloperId = row.DeveloperId,
                    FullName = row.FullName,
                    Status = row.Status,
                    Remark = row.Remark
                }).ToList();
            logger.LogInformation("ExecuteAsync => Attendance form loaded. BatchId={BatchId}", batchId);
            return Result<BulkAttendanceRequest>.Success(new BulkAttendanceRequest { BatchId = batchId, TrainingDate = date, Markings = rows });
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => GetAttendanceForm failed.");
            return Result<BulkAttendanceRequest>.Failure("Unable to complete the operation. Please try again.");
        }
    }

}
