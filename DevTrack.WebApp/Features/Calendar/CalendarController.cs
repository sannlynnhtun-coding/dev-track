using DevTrack.Features.TrainingManagement.Calendar;
using DevTrack.WebApp.Shared.Auth;
using DevTrack.Shared.Security;
using Microsoft.AspNetCore.Mvc;

namespace DevTrack.WebApp.Features.Calendar;

public sealed class CalendarController(CalendarModuleService module) : Controller
{
    [HttpGet, Permission(Permissions.TrainingWrite), ActionName("Edit")]
    public async Task<IActionResult> EditAsync(int id, CancellationToken cancellationToken)
    {
        var result = await module.GetCalendarDayAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            return NotFound();
        }
        var day = result.Data!;
        ViewBag.Date = day.TrainingDate;
        return View(new CalendarDayRequest { Id=day.Id, DayType=day.DayType, AssignmentTitle=day.AssignmentTitle,
            AssignmentDueDate=day.AssignmentDueDate, Remark=day.Remark });
    }

    [HttpPost, Permission(Permissions.TrainingWrite), ActionName("Edit")]
    public async Task<IActionResult> EditAsync(CalendarDayRequest request, CancellationToken cancellationToken)
    {
        var result = await module.UpdateCalendarDayAsync(request, cancellationToken);
        if (result.IsFailure)
        {
            ModelState.AddModelError("", result.Message);
            return View(request);
        }
        TempData["WorkflowSuccess"] = result.Message;
        return RedirectToAction("Edit", new { request.Id });
    }
}
