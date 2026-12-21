using System.Data;
using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Batches;

public sealed class UpdateAssignmentsAction(DbConnectionFactory connections, ILogger<UpdateAssignmentsAction> logger)
{
    public async Task<Result> ExecuteAsync(
        int batchId,
        List<int> selectedDeveloperIds,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => UpdateAssignments started.");
        try
        {
            if (selectedDeveloperIds is null || selectedDeveloperIds.Any(id => id <= 0))
            {
                logger.LogWarning("ExecuteAsync => Assignment selection is required.");
                return Result.Failure("Choose developers to assign.");
            }

            await using var connection = connections.CreateConnection();
            var error = await connection.QuerySingleOrDefaultAsync<string>(new CommandDefinition(
                "dbo.UpdateAssignments", new { BatchId = batchId, DeveloperIds = System.Text.Json.JsonSerializer.Serialize(selectedDeveloperIds) },
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken));
            if (error is not null)
            {
                logger.LogWarning("ExecuteAsync => Assignment selection rejected. Reason={Reason}", error);
                return Result.Failure(error);
            }

            logger.LogInformation("ExecuteAsync => Batch assignments updated. BatchId={BatchId}", batchId);
            return Result.Success("Batch assignments updated successfully.");
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => UpdateAssignments failed.");
            return Result.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
