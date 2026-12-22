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
            await connection.OpenAsync(cancellationToken);
            await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
            var exists = await connection.ExecuteScalarAsync<bool>(new CommandDefinition(
                "SELECT EXISTS (SELECT 1 FROM TblBatches WHERE Id = @BatchId);",
                new { BatchId = batchId }, transaction, cancellationToken: cancellationToken));
            if (!exists)
            {
                logger.LogWarning("ExecuteAsync => Batch not found. BatchId={BatchId}", batchId);
                return Result.Failure("Batch not found.");
            }

            var developerCount = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                "SELECT COUNT(*) FROM TblDevelopers WHERE Id IN @DeveloperIds;",
                new { DeveloperIds = selectedDeveloperIds }, transaction, cancellationToken: cancellationToken));
            if (developerCount != selectedDeveloperIds.Count)
            {
                logger.LogWarning("ExecuteAsync => Choose distinct, existing developers.");
                return Result.Failure("Choose distinct, existing developers.");
            }

            await connection.ExecuteAsync(new CommandDefinition(
                "DELETE FROM TblBatchDevelopers WHERE BatchId = @BatchId;", new { BatchId = batchId },
                transaction, cancellationToken: cancellationToken));
            foreach (var developerId in selectedDeveloperIds)
            {
                await connection.ExecuteAsync(new CommandDefinition(
                    "INSERT INTO TblBatchDevelopers (BatchId, DeveloperId) VALUES (@BatchId, @DeveloperId);",
                    new { BatchId = batchId, DeveloperId = developerId }, transaction, cancellationToken: cancellationToken));
            }
            await transaction.CommitAsync(cancellationToken);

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
