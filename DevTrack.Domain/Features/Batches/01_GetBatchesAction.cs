using System.Data;
using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Batches;

public sealed class GetBatchesAction(DbConnectionFactory connections, ILogger<GetBatchesAction> logger)
{
    public async Task<PagedResult<BatchResponse>> ExecuteAsync(
        PaginationRequest request,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => GetBatches started.");
        try
        {
            if (request is null || request.PageNumber < 1 || request.PageSize < 1 || request.PageSize > PaginationRequest.MaximumPageSize)
            {
                logger.LogWarning("ExecuteAsync => Invalid pagination.");
                return PagedResult<BatchResponse>.Failure("Choose a positive page number and a page size between 1 and 1000.");
            }

            await using var connection = connections.CreateConnection();
            using var results = await connection.QueryMultipleAsync(new CommandDefinition(
                DatabaseQueries.Get("GetBatches"), new { request.PageNumber, request.PageSize }, commandType: CommandType.Text, cancellationToken: cancellationToken));
            var totalCount = await results.ReadSingleAsync<int>();
            var rows = (await results.ReadAsync<BatchListRow>()).Select(row => new BatchResponse
                {
                    Id = row.Id,
                    BatchName = row.BatchName,
                    MentorName = row.MentorName,
                    StartDate = row.StartDate,
                    EndDate = row.EndDate,
                    TrainingMonths = row.TrainingMonths
                }).ToList();
            logger.LogInformation("ExecuteAsync => GetBatches completed. Count={Count}", rows.Count);
            return PagedResult<BatchResponse>.Success(rows, new Pagination(request.PageNumber, request.PageSize, totalCount));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => GetBatches failed.");
            return PagedResult<BatchResponse>.Failure("Unable to complete the operation. Please try again.");
        }
    }

}
