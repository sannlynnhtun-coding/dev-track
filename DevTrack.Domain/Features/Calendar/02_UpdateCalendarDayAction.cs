using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Features.TrainingManagement.Calendar;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Calendar;

public sealed class UpdateCalendarDayAction(DbConnectionFactory connections, ILogger<UpdateCalendarDayAction> logger)
{
    public async Task<Result> ExecuteAsync(CalendarDayRequest request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => UpdateCalendarDay started.");
        try
        {
            if (request is null || request.DayType is not ("Class Day" or "Replacement Day" or "Assignment Day" or "Holiday" or "Close Day")
                || request.AssignmentTitle?.Length > 250 || request.Remark?.Length > 500
                || (request.DayType == "Assignment Day" && string.IsNullOrWhiteSpace(request.AssignmentTitle))
                || (string.IsNullOrWhiteSpace(request.AssignmentTitle) != (request.AssignmentDueDate is null)))
            {
                logger.LogWarning("ExecuteAsync => Invalid calendar details.");
                return Result.Failure("Choose a valid day type and provide both assignment title and due date when assigning work.");
            }
            await using var connection = connections.CreateConnection();
            await connection.OpenAsync(cancellationToken);
            await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
            var day = await connection.QuerySingleOrDefaultAsync<DevTrack.Database.Entities.TblTrainingCalendar>(new CommandDefinition(
                "SELECT * FROM TblTrainingCalendar WHERE Id = @Id;", new { request.Id }, transaction, cancellationToken: cancellationToken));
            if (day is null || request.AssignmentDueDate < day.TrainingDate)
            {
                logger.LogWarning("ExecuteAsync => Calendar day or due date is invalid.");
                return Result.Failure("Choose an existing calendar day and a due date on or after it.");
            }
            var isRequired = request.DayType is "Class Day" or "Replacement Day";
            var recorded = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                "SELECT (SELECT COUNT(*) FROM TblAttendanceRecords WHERE BatchId=@BatchId AND TrainingDate=@Date) + (SELECT COUNT(*) FROM TblLeaveRecords WHERE BatchId=@BatchId AND LeaveDate=@Date);",
                new { day.BatchId, Date = day.TrainingDate }, transaction, cancellationToken: cancellationToken));
            var submissions = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                "SELECT COUNT(*) FROM TblAssignmentSubmissions WHERE BatchId=@BatchId AND TrainingDate=@Date;",
                new { day.BatchId, Date = day.TrainingDate }, transaction, cancellationToken: cancellationToken));
            if ((!isRequired && recorded > 0) || (submissions > 0 && request.AssignmentTitle != day.AssignmentTitle))
            {
                logger.LogWarning("ExecuteAsync => Calendar change conflicts with existing records.");
                return Result.Failure("This date has attendance, leave, or submissions. Preserve its class eligibility and assigned work.");
            }
            await connection.ExecuteAsync(new CommandDefinition(
                "UPDATE TblTrainingCalendar SET DayType=@DayType, IsAttendanceRequired=@IsRequired, AssignmentTitle=@AssignmentTitle, AssignmentDueDate=@AssignmentDueDate, Remark=@Remark WHERE Id=@Id;",
                new { request.Id, request.DayType, IsRequired = isRequired, request.AssignmentTitle, request.AssignmentDueDate, request.Remark },
                transaction, cancellationToken: cancellationToken));
            await transaction.CommitAsync(cancellationToken);
            logger.LogInformation("ExecuteAsync => Calendar updated. CalendarId={CalendarId}", request.Id);
            return Result.Success("Calendar updated.");
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => UpdateCalendarDay failed.");
            return Result.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
