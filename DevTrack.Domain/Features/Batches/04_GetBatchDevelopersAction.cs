using System.Data;
using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Batches;

public sealed class GetBatchDevelopersAction(DbConnectionFactory connections, ILogger<GetBatchDevelopersAction> logger)
{
    public async Task<Result<List<BatchAssignmentModel>>> ExecuteAsync(
        int batchId,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => GetBatchDevelopers started.");
        try
        {
            await using var connection = connections.CreateConnection();
            var rows = (await connection.QueryAsync<BatchDeveloperRow>(new CommandDefinition(
                DatabaseQueries.Get("GetBatchDevelopers"), new { BatchId = batchId }, commandType: CommandType.Text, cancellationToken: cancellationToken))).Select(row => new BatchAssignmentModel
                {
                    DeveloperId = row.DeveloperId,
                    FullName = row.FullName,
                    DeveloperCode = row.DeveloperCode,
                    IsAssigned = row.IsAssigned
                }).ToList();
            logger.LogInformation("ExecuteAsync => GetBatchDevelopers completed. Count={Count}", rows.Count);
            return Result<List<BatchAssignmentModel>>.Success(rows);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => GetBatchDevelopers failed.");
            return Result<List<BatchAssignmentModel>>.Failure("Unable to complete the operation. Please try again.");
        }
    }

}
