using System.Data;
using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Training;

public sealed class GetFullAttendanceSummaryAction(
    DbConnectionFactory connections,
    ILogger<GetFullAttendanceSummaryAction> logger)
{
    public async Task<Result<List<AttendanceSummaryResponse>>> ExecuteAsync(
        int batchId,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => GetFullAttendanceSummary started.");
        try
        {
            await using var connection = connections.CreateConnection();
            using var results = await connection.QueryMultipleAsync(new CommandDefinition(
                DatabaseQueries.Get("GetAttendanceSummary"), new { BatchId = batchId, PageNumber = 1, PageSize = int.MaxValue }, commandType: CommandType.Text, cancellationToken: cancellationToken));
            await results.ReadSingleAsync<int>();
            var rows = (await results.ReadAsync<AttendanceSummaryRow>()).Select(row => row.ToResponse()).ToList();
            logger.LogInformation("ExecuteAsync => Attendance report completed. Count={Count}", rows.Count);
            return Result<List<AttendanceSummaryResponse>>.Success(rows);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => GetFullAttendanceSummary failed.");
            return Result<List<AttendanceSummaryResponse>>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
