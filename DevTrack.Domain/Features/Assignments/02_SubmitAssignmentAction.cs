using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Features.TrainingManagement.Assignments;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Assignments;

public sealed class SubmitAssignmentAction(DbConnectionFactory connections, ILogger<SubmitAssignmentAction> logger)
{
    public async Task<Result> ExecuteAsync(AssignmentRequest request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => SubmitAssignment started.");
        try
        {
            if (request is null || string.IsNullOrWhiteSpace(request.SubmissionText) || request.SubmissionText.Length > 4000)
            {
                logger.LogWarning("ExecuteAsync => Submission text is required and limited to 4000 characters.");
                return Result.Failure("Provide submission text of up to 4000 characters.");
            }
            await using var connection = connections.CreateConnection();
            await connection.OpenAsync(cancellationToken);
            await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
            var eligible = await connection.ExecuteScalarAsync<bool>(new CommandDefinition(
                "SELECT EXISTS(SELECT 1 FROM TblBatchDevelopers bd JOIN TblTrainingCalendar c ON c.BatchId=bd.BatchId WHERE bd.BatchId=@BatchId AND bd.DeveloperId=@DeveloperId AND c.TrainingDate=@TrainingDate AND c.IsAttendanceRequired=1 AND trim(COALESCE(c.AssignmentTitle,''))<>'');",
                request, transaction, cancellationToken: cancellationToken));
            var reviewed = await connection.ExecuteScalarAsync<bool>(new CommandDefinition(
                "SELECT EXISTS(SELECT 1 FROM TblAssignmentSubmissions WHERE BatchId=@BatchId AND DeveloperId=@DeveloperId AND TrainingDate=@TrainingDate AND Score IS NOT NULL);",
                request, transaction, cancellationToken: cancellationToken));
            if (!eligible || reviewed)
            {
                logger.LogWarning("ExecuteAsync => Submission is not eligible or has already been reviewed.");
                return Result.Failure("Choose a rostered developer and assigned class date. Reviewed submissions cannot be replaced.");
            }
            await connection.ExecuteAsync(new CommandDefinition(
                "INSERT INTO TblAssignmentSubmissions(BatchId,DeveloperId,TrainingDate,IsSubmitted,SubmissionDate,SubmissionText) VALUES(@BatchId,@DeveloperId,@TrainingDate,1,@Now,@SubmissionText) ON CONFLICT(BatchId,DeveloperId,TrainingDate) DO UPDATE SET IsSubmitted=1, SubmissionDate=@Now, SubmissionText=@SubmissionText;",
                new { request.BatchId, request.DeveloperId, request.TrainingDate, request.SubmissionText, Now=DateTime.UtcNow }, transaction, cancellationToken: cancellationToken));
            await transaction.CommitAsync(cancellationToken);
            logger.LogInformation("ExecuteAsync => Assignment submitted. BatchId={BatchId}", request.BatchId);
            return Result.Success("Assignment submitted.");
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => SubmitAssignment failed.");
            return Result.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
