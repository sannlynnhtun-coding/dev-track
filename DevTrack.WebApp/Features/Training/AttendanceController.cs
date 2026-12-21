using System.Globalization;
using DevTrack.Features.TrainingManagement.Training;
using DevTrack.Shared;
using DevTrack.Shared.Security;
using DevTrack.WebApp.Shared;
using DevTrack.WebApp.Shared.Auth;
using Microsoft.AspNetCore.Mvc;

namespace DevTrack.WebApp.Features.Training;

public class AttendanceController(TrainingModuleService module) : Controller
{
    [Permission(Permissions.TrainingRead)]
    [ActionName("Index")]
    public async Task<IActionResult> IndexAsync(int? batchId, int pageAt = 1, CancellationToken cancellationToken = default)
    {
        var result = await module.GetAttendancePageAsync(new(batchId, pageAt), cancellationToken);
        if (result.IsFailure)
        {
            return Failure(result);
        }

        ViewBag.Batches = result.Data!.Batches;
        ViewBag.SelectedBatchId = batchId;
        return View(result.Data.Summary);
    }

    [Permission(Permissions.TrainingRead)]
    [ActionName("Schedule")]
    public async Task<IActionResult> ScheduleAsync(int batchId, int pageAt = 1, CancellationToken cancellationToken = default)
    {
        var result = await module.GetScheduleAsync(new(batchId, pageAt), cancellationToken);
        if (result.IsFailure)
        {
            return Failure(result);
        }

        ViewBag.Batch = result.Data!.Batch;
        return View(result.Data.Schedule);
    }

    [Permission(Permissions.TrainingWrite)]
    [ActionName("Mark")]
    public async Task<IActionResult> MarkAsync(int batchId, string? date, CancellationToken cancellationToken = default)
    {
        var result = await module.GetAttendanceFormAsync(new(batchId, date), cancellationToken);
        return result.IsSuccess ? ShowForm(result.Data!) : Failure(result);
    }

    [HttpPost]
    [Permission(Permissions.TrainingWrite)]
    [ActionName("Mark")]
    public async Task<IActionResult> MarkAsync(BulkAttendanceRequest request, CancellationToken cancellationToken = default)
    {
        var result = await module.MarkBulkAttendanceAsync(request, cancellationToken);
        if (result.IsFailure)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            var date = request.TrainingDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            var form = await module.GetAttendanceFormAsync(new(request.BatchId, date), cancellationToken);
            return form.IsSuccess ? ShowForm(form.Data!) : Failure(form);
        }

        TempData["WorkflowSuccess"] = $"{result.Message} Batch ID: {request.BatchId}. Date: {request.TrainingDate:yyyy-MM-dd}. Markings: {request.Markings.Count}.";
        return RedirectToAction("Index", new { batchId = request.BatchId });
    }

    [Permission(Permissions.TrainingRead)]
    [ActionName("Download")]
    public async Task<IActionResult> DownloadAsync(int batchId, CancellationToken cancellationToken = default)
    {
        var result = await module.DownloadAttendanceAsync(new(batchId), cancellationToken);
        return result.IsSuccess
            ? File(result.Data!.Content, "text/csv", result.Data.FileName)
            : Failure(result);
    }

    private ViewResult ShowForm(LoadAttendanceFormAction.Response response)
    {
        ViewBag.Batch = response.Batch;
        ViewBag.ClassDays = response.ClassDays;
        ViewBag.TargetDate = response.Date;
        return View("Mark", response.Form);
    }

    private ViewResult Failure(Result result)
    {
        var view = View("WorkflowFailure", result.Message);
        view.StatusCode = result.ErrorCode == ScreenErrors.NotFound ? StatusCodes.Status404NotFound : StatusCodes.Status400BadRequest;
        return view;
    }
}
