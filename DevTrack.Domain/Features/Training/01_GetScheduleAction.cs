using System.Data;
using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Training;

public sealed class GetScheduleAction(DbConnectionFactory connections, ILogger<GetScheduleAction> logger)
{
    public async Task<PagedResult<TrainingCalendarResponse>> ExecuteAsync(
        int batchId,
        PaginationRequest request,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => GetSchedule started.");
        try
        {
            if (request is null || request.PageNumber < 1 || request.PageSize < 1 || request.PageSize > PaginationRequest.MaximumPageSize)
            {
                logger.LogWarning("ExecuteAsync => Invalid pagination.");
                return PagedResult<TrainingCalendarResponse>.Failure("Choose a positive page number and a page size between 1 and 1000.");
            }

            await using var connection = connections.CreateConnection();
            using var results = await connection.QueryMultipleAsync(new CommandDefinition(
                DatabaseQueries.Get("GetSchedule"), new { BatchId = batchId, request.PageNumber, request.PageSize }, commandType: CommandType.Text, cancellationToken: cancellationToken));
            var totalCount = await results.ReadSingleAsync<int>();
            var rows = (await results.ReadAsync<ScheduleRow>()).Select(row => new TrainingCalendarResponse
                {
                    Id = row.Id,
                    BatchId = row.BatchId,
                    TrainingDate = row.TrainingDate,
                    DayType = row.DayType,
                    IsAttendanceRequired = row.IsAttendanceRequired,
                    AssignmentTitle = row.AssignmentTitle,
                    AssignmentDueDate = row.AssignmentDueDate,
                    Remark = row.Remark,
                    IsAttendanceMarked = row.IsAttendanceMarked
                }).ToList();
            logger.LogInformation("ExecuteAsync => GetSchedule completed. Count={Count}", rows.Count);
            return PagedResult<TrainingCalendarResponse>.Success(rows, new Pagination(request.PageNumber, request.PageSize, totalCount));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => GetSchedule failed.");
            return PagedResult<TrainingCalendarResponse>.Failure("Unable to complete the operation. Please try again.");
        }
    }

}
