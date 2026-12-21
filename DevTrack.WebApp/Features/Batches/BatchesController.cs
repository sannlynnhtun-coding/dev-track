using DevTrack.WebApp.Shared;
using DevTrack.WebApp.Shared.Auth;
using DevTrack.Shared.Security;
using DevTrack.Features.TrainingManagement.Batches;
using DevTrack.Shared;
using Microsoft.AspNetCore.Mvc;

namespace DevTrack.WebApp.Features.Batches;

public class BatchesController(BatchesModuleService module) : Controller
{
    [Permission(Permissions.BatchesRead)]
    [ActionName("Index")]
    public async Task<IActionResult> IndexAsync(int pageAt = 1, CancellationToken cancellationToken = default)
    {
        #region Index

        var result = await module.GetBatchesAsync(new PaginationRequest { PageNumber = pageAt }, cancellationToken);


        if (result.IsFailure)
        {
            var failureView = View("WorkflowFailure", result.Message);
            failureView.StatusCode = 400;

            return failureView;
        }

        return View(result);

        #endregion
    }

    [Permission(Permissions.BatchesWrite)]
    public IActionResult Create()
    {
        #region Create

        return View(new BatchRequest { StartDate = DateOnly.FromDateTime(DateTime.Today), EndDate = DateOnly.FromDateTime(DateTime.Today.AddMonths(2)) });

        #endregion
    }

    [HttpPost]
    [Permission(Permissions.BatchesWrite)]
    [ActionName("Create")]
    public async Task<IActionResult> CreateAsync(BatchRequest request, CancellationToken cancellationToken = default)
    {
        #region Create

        var result = await module.CreateBatchAsync(request, cancellationToken);

        if (result.IsFailure)
        {
            ModelState.AddModelError("", result.Message);

            return View(request);
        }

        TempData["WorkflowSuccess"] = $"{result.Message} Batch ID: {result.Data!.Id}.";

        return RedirectToAction("Index");

        #endregion
    }

    [Permission(Permissions.BatchesWrite)]
    [ActionName("ManageDevelopers")]
    public async Task<IActionResult> ManageDevelopersAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await module.GetAssignmentsAsync(new(id), cancellationToken);
        return result.IsSuccess ? ShowAssignments(result.Data!) : Failure(result);
    }

    [HttpPost]
    [Permission(Permissions.BatchesWrite)]
    [ActionName("ManageDevelopers")]
    public async Task<IActionResult> ManageDevelopersAsync(int id, List<int> selectedDeveloperIds, CancellationToken cancellationToken = default)
    {
        var result = await module.UpdateBatchAssignmentsAsync(id, selectedDeveloperIds, cancellationToken);
        if (result.IsFailure)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            var form = await module.GetAssignmentsAsync(new(id), cancellationToken);
            return form.IsSuccess ? ShowAssignments(form.Data!) : Failure(form);
        }

        TempData["WorkflowSuccess"] = $"{result.Message} Batch ID: {id}. Assigned developers: {selectedDeveloperIds.Count}.";
        return RedirectToAction("Index");
    }

    private ViewResult ShowAssignments(LoadAssignmentsAction.Response response)
    {
        ViewBag.Batch = response.Batch;
        return View("ManageDevelopers", response.Developers);
    }

    private ViewResult Failure(Result result)
    {
        var view = View("WorkflowFailure", result.Message);
        view.StatusCode = result.ErrorCode == ScreenErrors.NotFound ? StatusCodes.Status404NotFound : StatusCodes.Status400BadRequest;
        return view;
    }
}
