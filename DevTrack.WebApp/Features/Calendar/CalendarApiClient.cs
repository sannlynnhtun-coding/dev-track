using DevTrack.WebApp.Shared.Http;
using DevTrack.Features.TrainingManagement.Calendar;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Calendar;

public sealed class CalendarApiClient(IHttpClientFactory factory, ILogger<CalendarApiClient> logger)
    : ApiClientBase(factory, logger)
{
    public async Task<Result<CalendarDayResponse>> GetCalendarDayAsync(int id, CancellationToken cancellationToken)
    {
        return await GetAsync<Result<CalendarDayResponse>>($"/api/calendar/{id}", Result<CalendarDayResponse>.Failure, cancellationToken);
    }

    public async Task<Result> UpdateCalendarDayAsync(CalendarDayRequest request, CancellationToken cancellationToken)
    {
        return await PostAsync<CalendarDayRequest, Result>("/api/calendar/update", request, Result.Failure, cancellationToken);
    }
}
