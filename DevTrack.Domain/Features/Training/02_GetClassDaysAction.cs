using System.Data;
using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Training;

public sealed class GetClassDaysAction(DbConnectionFactory connections, ILogger<GetClassDaysAction> logger)
{
    public async Task<Result<List<DateOnly>>> ExecuteAsync(int batchId, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => GetClassDays started.");
        try
        {
            await using var connection = connections.CreateConnection();
            var rows = (await connection.QueryAsync<DateOnly>(new CommandDefinition(
                DatabaseQueries.Get("GetClassDays"), new { BatchId = batchId }, commandType: CommandType.Text, cancellationToken: cancellationToken))).ToList();
            logger.LogInformation("ExecuteAsync => GetClassDays completed. Count={Count}", rows.Count);
            return Result<List<DateOnly>>.Success(rows);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => GetClassDays failed.");
            return Result<List<DateOnly>>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
