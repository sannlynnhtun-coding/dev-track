using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Calendar;

public sealed class GetCalendarDayAction(DbConnectionFactory connections, ILogger<GetCalendarDayAction> logger)
{
    public async Task<Result<CalendarDayResponse>> ExecuteAsync(int id, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => GetCalendarDay started.");
        try
        {
            await using var connection = connections.CreateConnection();
            var day = await connection.QuerySingleOrDefaultAsync<DevTrack.Database.Entities.TblTrainingCalendar>(
                new CommandDefinition("SELECT * FROM TblTrainingCalendar WHERE Id = @Id;", new { Id = id }, cancellationToken: cancellationToken));
            if (day is null)
            {
                logger.LogWarning("ExecuteAsync => Calendar day not found.");
                return Result<CalendarDayResponse>.Failure("Calendar day not found.");
            }
            logger.LogInformation("ExecuteAsync => Calendar day loaded.");
            return Result<CalendarDayResponse>.Success(new CalendarDayResponse
            {
                Id = day.Id, BatchId = day.BatchId, TrainingDate = day.TrainingDate, DayType = day.DayType,
                AssignmentTitle = day.AssignmentTitle, AssignmentDueDate = day.AssignmentDueDate, Remark = day.Remark
            });
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => GetCalendarDay failed.");
            return Result<CalendarDayResponse>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
