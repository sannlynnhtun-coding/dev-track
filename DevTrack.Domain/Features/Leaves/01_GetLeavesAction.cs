using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Leaves;

public sealed class GetLeavesAction(DbConnectionFactory connections, ILogger<GetLeavesAction> logger)
{
    public async Task<Result<LeavePage>> ExecuteAsync(int batchId, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => GetLeaves started.");
        try
        {
            await using var connection = connections.CreateConnection();
            using var results = await connection.QueryMultipleAsync(new CommandDefinition(DatabaseQueries.Get("GetLeaves"),
                new { BatchId=batchId }, cancellationToken: cancellationToken));
            var items = (await results.ReadAsync<LeaveRow>()).Select(row => new LeaveResponse
            {
                Id=row.Id, DeveloperId=row.DeveloperId, FullName=row.FullName, LeaveDate=row.LeaveDate,
                Reason=row.Reason, Status=row.Status, ApprovedBy=row.ApprovedBy, DecisionNote=row.DecisionNote
            }).ToList();
            var developers = (await results.ReadAsync<DevTrack.Features.TrainingManagement.Training.DeveloperOption>()).ToList();
            var dates = (await results.ReadAsync<DevTrack.Features.TrainingManagement.Training.TrainingDateOption>()).ToList();
            logger.LogInformation("ExecuteAsync => Leaves data loaded.");
            return Result<LeavePage>.Success(new LeavePage { BatchId=batchId, Items=items, Developers=developers, Dates=dates });
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => GetLeaves failed.");
            logger.LogInformation("ExecuteAsync => Leaves data loaded.");
            return Result<LeavePage>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
