using DevTrack.Features.TrainingManagement.Calendar;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Calendar;

public sealed class GetCalendarDayAction(CalendarApiClient api, ILogger<GetCalendarDayAction> logger)
{
    public async Task<Result<CalendarDayResponse>> ExecuteAsync(int id, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => GetCalendarDay started.");
        try
        {
            var result = await api.GetCalendarDayAsync(id, cancellationToken);
            logger.LogInformation("ExecuteAsync => GetCalendarDay completed. IsSuccess={IsSuccess}", result.IsSuccess);
            return result;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => GetCalendarDay failed.");
            return Result<CalendarDayResponse>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
