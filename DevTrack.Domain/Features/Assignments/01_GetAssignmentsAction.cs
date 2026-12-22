using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Assignments;

public sealed class GetAssignmentsAction(DbConnectionFactory connections, ILogger<GetAssignmentsAction> logger)
{
    public async Task<Result<AssignmentPage>> ExecuteAsync(int batchId, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => GetAssignments started.");
        try
        {
            await using var connection = connections.CreateConnection();
            using var results = await connection.QueryMultipleAsync(new CommandDefinition(DatabaseQueries.Get("GetAssignments"),
                new { BatchId=batchId }, cancellationToken: cancellationToken));
            var items = (await results.ReadAsync<AssignmentRow>()).Select(row => new AssignmentResponse
            {
                Id=row.Id, DeveloperId=row.DeveloperId, FullName=row.FullName, TrainingDate=row.TrainingDate,
                SubmissionText=row.SubmissionText, Score=row.Score, Feedback=row.Feedback
            }).ToList();
            var developers = (await results.ReadAsync<DevTrack.Features.TrainingManagement.Training.DeveloperOption>()).ToList();
            var dates = (await results.ReadAsync<DevTrack.Features.TrainingManagement.Training.TrainingDateOption>()).ToList();
            logger.LogInformation("ExecuteAsync => Assignments data loaded.");
            return Result<AssignmentPage>.Success(new AssignmentPage { BatchId=batchId, Items=items, Developers=developers, Dates=dates });
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => GetAssignments failed.");
            logger.LogInformation("ExecuteAsync => Assignments data loaded.");
            return Result<AssignmentPage>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
