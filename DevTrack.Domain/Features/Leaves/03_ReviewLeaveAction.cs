using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Features.TrainingManagement.Leaves;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Leaves;

public sealed class ReviewLeaveAction(DbConnectionFactory connections, ILogger<ReviewLeaveAction> logger)
{
    public async Task<Result> ExecuteAsync(LeaveReviewRequest request, int reviewerId, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => ReviewLeave started.");
        try
        {
            if (request is null || request.DecisionNote?.Length > 500)
            {
                logger.LogWarning("ExecuteAsync => Invalid leave review.");
                return Result.Failure("Provide a valid review with a note of up to 500 characters.");
            }
            await using var connection = connections.CreateConnection();
            await connection.OpenAsync(cancellationToken);
            await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
            var reviewer = await connection.QuerySingleOrDefaultAsync<string>(new CommandDefinition(
                "SELECT u.Username FROM TblUsers u WHERE u.Id=@ReviewerId AND u.IsActive=1 AND EXISTS(SELECT 1 FROM TblRolePermissions rp JOIN TblPermissions p ON p.Id=rp.PermissionId WHERE rp.RoleId=u.RoleId AND p.PermissionName='leaves.review');",
                new { ReviewerId=reviewerId }, transaction, cancellationToken: cancellationToken));
            var leave = await connection.QuerySingleOrDefaultAsync<DevTrack.Database.Entities.TblLeaveRecords>(new CommandDefinition(
                "SELECT * FROM TblLeaveRecords WHERE Id=@Id AND Status='Pending';", new { request.Id }, transaction, cancellationToken: cancellationToken));
            if (reviewer is null || leave is null)
            {
                logger.LogWarning("ExecuteAsync => Pending leave or authorized reviewer not found.");
                return Result.Failure("A pending request and authorized reviewer are required.");
            }
            if (request.Approve)
            {
                var quota = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                    "SELECT COALESCE(MonthlyLeaveAllowed,2) FROM TblBatches WHERE Id=@BatchId;", new { leave.BatchId }, transaction, cancellationToken: cancellationToken));
                var used = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                    "SELECT COUNT(*) FROM TblLeaveRecords WHERE BatchId=@BatchId AND DeveloperId=@DeveloperId AND Status='Approved' AND substr(LeaveDate,1,7)=@Month;",
                    new { leave.BatchId, leave.DeveloperId, Month=leave.LeaveDate.ToString("yyyy-MM") }, transaction, cancellationToken: cancellationToken));
                var eligible = await connection.ExecuteScalarAsync<bool>(new CommandDefinition(
                    "SELECT EXISTS(SELECT 1 FROM TblBatchDevelopers bd JOIN TblTrainingCalendar c ON c.BatchId=bd.BatchId WHERE bd.BatchId=@BatchId AND bd.DeveloperId=@DeveloperId AND c.TrainingDate=@Date AND c.IsAttendanceRequired=1);",
                    new { leave.BatchId, leave.DeveloperId, Date=leave.LeaveDate }, transaction, cancellationToken: cancellationToken));
                if (!eligible || used >= quota)
                {
                    logger.LogWarning("ExecuteAsync => Leave approval would exceed quota or no longer matches the roster.");
                    return Result.Failure("The monthly approved-leave limit is reached, or the developer/date is no longer eligible.");
                }
            }
            await connection.ExecuteAsync(new CommandDefinition(
                "UPDATE TblLeaveRecords SET Status=@Status, ApprovedBy=@Reviewer, ApprovedAt=@Now, DecisionNote=@DecisionNote WHERE Id=@Id;",
                new { request.Id, Status=request.Approve ? "Approved" : "Rejected", Reviewer=reviewer, Now=DateTime.UtcNow, request.DecisionNote }, transaction, cancellationToken: cancellationToken));
            await transaction.CommitAsync(cancellationToken);
            logger.LogInformation("ExecuteAsync => Leave reviewed. LeaveId={LeaveId}", request.Id);
            return Result.Success("Leave reviewed.");
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => ReviewLeave failed.");
            return Result.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
