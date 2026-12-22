using DevTrack.Features.TrainingManagement.Calendar;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Calendar;

public sealed class UpdateCalendarDayAction(CalendarApiClient api, ILogger<UpdateCalendarDayAction> logger)
{
    public async Task<Result> ExecuteAsync(CalendarDayRequest request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => UpdateCalendarDay started.");
        try
        {
            var result = await api.UpdateCalendarDayAsync(request, cancellationToken);
            logger.LogInformation("ExecuteAsync => UpdateCalendarDay completed. IsSuccess={IsSuccess}", result.IsSuccess);
            return result;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => UpdateCalendarDay failed.");
            return Result.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
