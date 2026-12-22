using DevTrack.Shared;
using DevTrack.Features.TrainingManagement.Calendar;

namespace DevTrack.Features.TrainingManagement.Calendar;

/// <summary>
/// Calendar workflow:
/// 1. GetCalendarDay
/// 2. UpdateCalendarDay
/// </summary>
public sealed class CalendarModuleService(
    GetCalendarDayAction getCalendarDay,
    UpdateCalendarDayAction updateCalendarDay)
{
    public async Task<Result<CalendarDayResponse>> GetCalendarDayAsync(int id, CancellationToken cancellationToken = default)
    {
        return await getCalendarDay.ExecuteAsync(id, cancellationToken);
    }

    public async Task<Result> UpdateCalendarDayAsync(CalendarDayRequest request, CancellationToken cancellationToken = default)
    {
        return await updateCalendarDay.ExecuteAsync(request, cancellationToken);
    }
}
