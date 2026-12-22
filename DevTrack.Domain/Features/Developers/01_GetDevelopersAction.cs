using System.Data;
using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Developers;

public sealed class GetDevelopersAction(DbConnectionFactory connections, ILogger<GetDevelopersAction> logger)
{
    public async Task<PagedResult<DeveloperResponse>> ExecuteAsync(
        PaginationRequest request,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => GetDevelopers started.");
        try
        {
            if (request is null || request.PageNumber < 1 || request.PageSize < 1 || request.PageSize > PaginationRequest.MaximumPageSize)
            {
                logger.LogWarning("ExecuteAsync => Invalid pagination.");
                return PagedResult<DeveloperResponse>.Failure("Choose a positive page number and a page size between 1 and 1000.");
            }

            await using var connection = connections.CreateConnection();
            using var results = await connection.QueryMultipleAsync(new CommandDefinition(
                DatabaseQueries.Get("GetDevelopers"), new { request.PageNumber, request.PageSize }, commandType: CommandType.Text, cancellationToken: cancellationToken));
            var totalCount = await results.ReadSingleAsync<int>();
            var rows = (await results.ReadAsync<DeveloperListRow>()).Select(row => new DeveloperResponse
                {
                    Id = row.Id,
                    FullName = row.FullName,
                    DeveloperCode = row.DeveloperCode,
                    Email = row.Email,
                    IsActive = row.IsActive
                }).ToList();
            logger.LogInformation("ExecuteAsync => GetDevelopers completed. Count={Count}", rows.Count);
            return PagedResult<DeveloperResponse>.Success(rows, new Pagination(request.PageNumber, request.PageSize, totalCount));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => GetDevelopers failed.");
            return PagedResult<DeveloperResponse>.Failure("Unable to complete the operation. Please try again.");
        }
    }

}
