using System.Data;
using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Training;

public sealed class GetAttendanceSummaryAction(
    DbConnectionFactory connections,
    ILogger<GetAttendanceSummaryAction> logger)
{
    public async Task<PagedResult<AttendanceSummaryResponse>> ExecuteAsync(
        int batchId,
        PaginationRequest request,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => GetAttendanceSummary started.");
        try
        {
            if (request is null || request.PageNumber < 1 || request.PageSize < 1 || request.PageSize > PaginationRequest.MaximumPageSize)
            {
                logger.LogWarning("ExecuteAsync => Invalid pagination.");
                return PagedResult<AttendanceSummaryResponse>.Failure("Choose a positive page number and a page size between 1 and 1000.");
            }

            await using var connection = connections.CreateConnection();
            using var results = await connection.QueryMultipleAsync(new CommandDefinition(
                DatabaseQueries.Get("GetAttendanceSummary"), new { BatchId = batchId, request.PageNumber, request.PageSize }, commandType: CommandType.Text, cancellationToken: cancellationToken));
            var totalCount = await results.ReadSingleAsync<int>();
            var rows = (await results.ReadAsync<AttendanceSummaryRow>()).Select(row => row.ToResponse()).ToList();
            logger.LogInformation("ExecuteAsync => GetAttendanceSummary completed. Count={Count}", rows.Count);
            return PagedResult<AttendanceSummaryResponse>.Success(rows, new Pagination(request.PageNumber, request.PageSize, totalCount));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => GetAttendanceSummary failed.");
            return PagedResult<AttendanceSummaryResponse>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
