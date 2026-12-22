using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Features.TrainingManagement.Assignments;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Assignments;

public sealed class ReviewAssignmentAction(DbConnectionFactory connections, ILogger<ReviewAssignmentAction> logger)
{
    public async Task<Result> ExecuteAsync(AssignmentReviewRequest request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => ReviewAssignment started.");
        try
        {
            if (request is null || request.Score is < 0 or > 100 || request.Feedback?.Length > 500)
            {
                logger.LogWarning("ExecuteAsync => Invalid score or feedback.");
                return Result.Failure("Use a score from 0 to 100 and feedback of up to 500 characters.");
            }
            await using var connection = connections.CreateConnection();
            var changed = await connection.ExecuteAsync(new CommandDefinition(
                "UPDATE TblAssignmentSubmissions SET Score=@Score, Feedback=@Feedback WHERE Id=@Id AND IsSubmitted=1;",
                request, cancellationToken: cancellationToken));
            if (changed != 1)
            {
                logger.LogWarning("ExecuteAsync => Submitted assignment not found.");
                return Result.Failure("Submitted assignment not found.");
            }
            logger.LogInformation("ExecuteAsync => Assignment reviewed. SubmissionId={SubmissionId}", request.Id);
            return Result.Success("Assignment reviewed.");
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => ReviewAssignment failed.");
            return Result.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
