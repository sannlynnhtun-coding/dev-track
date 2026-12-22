using DevTrack.Features.TrainingManagement.Calendar;
using DevTrack.Api.Shared.Auth;
using DevTrack.Shared.Security;
using Microsoft.AspNetCore.Mvc;

namespace DevTrack.Api.Features.Calendar;

[ApiController, Route("api/calendar")]
public sealed class CalendarController(CalendarModuleService module) : ControllerBase
{
    [HttpGet("{id:int}"), Permission(Permissions.TrainingRead)]
    public async Task<IActionResult> GetAsync(int id, CancellationToken cancellationToken)
    {
        return Ok(await module.GetCalendarDayAsync(id, cancellationToken));
    }

    [HttpPost("update"), Permission(Permissions.TrainingWrite)]
    public async Task<IActionResult> UpdateAsync(CalendarDayRequest request, CancellationToken cancellationToken)
    {
        return Ok(await module.UpdateCalendarDayAsync(request, cancellationToken));
    }
}
