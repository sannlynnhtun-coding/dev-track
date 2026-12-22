using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Features.TrainingManagement.Leaves;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Leaves;

public sealed class RequestLeaveAction(DbConnectionFactory connections, ILogger<RequestLeaveAction> logger)
{
    public async Task<Result> ExecuteAsync(LeaveRequest request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => RequestLeave started.");
        try
        {
            if (request is null || string.IsNullOrWhiteSpace(request.Reason) || request.Reason.Length > 500)
            {
                logger.LogWarning("ExecuteAsync => Leave reason is required and limited to 500 characters.");
                return Result.Failure("Provide a reason of up to 500 characters.");
            }
            await using var connection = connections.CreateConnection();
            await connection.OpenAsync(cancellationToken);
            await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
            var eligible = await connection.ExecuteScalarAsync<bool>(new CommandDefinition(
                "SELECT EXISTS(SELECT 1 FROM TblBatchDevelopers bd JOIN TblTrainingCalendar c ON c.BatchId=bd.BatchId WHERE bd.BatchId=@BatchId AND bd.DeveloperId=@DeveloperId AND c.TrainingDate=@LeaveDate AND c.IsAttendanceRequired=1);",
                request, transaction, cancellationToken: cancellationToken));
            var duplicate = await connection.ExecuteScalarAsync<bool>(new CommandDefinition(
                "SELECT EXISTS(SELECT 1 FROM TblLeaveRecords WHERE BatchId=@BatchId AND DeveloperId=@DeveloperId AND LeaveDate=@LeaveDate);",
                request, transaction, cancellationToken: cancellationToken));
            if (!eligible || duplicate)
            {
                logger.LogWarning("ExecuteAsync => Leave request is not eligible or already exists.");
                return Result.Failure("Choose a rostered developer and class date without an existing leave request.");
            }
            await connection.ExecuteAsync(new CommandDefinition(
                "INSERT INTO TblLeaveRecords(BatchId,DeveloperId,LeaveDate,Reason,Status) VALUES(@BatchId,@DeveloperId,@LeaveDate,@Reason,'Pending');",
                request, transaction, cancellationToken: cancellationToken));
            await transaction.CommitAsync(cancellationToken);
            logger.LogInformation("ExecuteAsync => Leave requested. BatchId={BatchId}", request.BatchId);
            return Result.Success("Leave requested.");
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => RequestLeave failed.");
            return Result.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
