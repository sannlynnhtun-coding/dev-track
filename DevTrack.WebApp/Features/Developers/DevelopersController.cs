using DevTrack.WebApp.Shared.Auth;
using DevTrack.Shared.Security;
using DevTrack.Features.TrainingManagement.Developers;
using DevTrack.Shared;
using Microsoft.AspNetCore.Mvc;

namespace DevTrack.WebApp.Features.Developers;

public class DevelopersController(DevelopersModuleService module) : Controller
{
    [Permission(Permissions.DevelopersRead)]
    [ActionName("Index")]
    public async Task<IActionResult> IndexAsync(int pageAt = 1, CancellationToken cancellationToken = default)
    {
        #region Index

        var result = await module.GetDevelopersAsync(new PaginationRequest { PageNumber = pageAt }, cancellationToken);


        if (result.IsFailure)
        {
            var failureView = View("WorkflowFailure", result.Message);
            failureView.StatusCode = 400;

            return failureView;
        }

        return View(result);

        #endregion
    }

    [Permission(Permissions.DevelopersRead)]
    [ActionName("Details")]
    public async Task<IActionResult> DetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        #region Details

        var result = await module.GetDeveloperByIdAsync(id, cancellationToken);


        if (result.IsFailure)
        {
            var failureView = View("WorkflowFailure", result.Message);
            failureView.StatusCode = 404;

            return failureView;
        }

        return View(result.Data);

        #endregion
    }

    [Permission(Permissions.DevelopersWrite)]
    public IActionResult Create()
    {
        #region Create

        return View(new DeveloperRequest());

        #endregion
    }

    [HttpPost]
    [Permission(Permissions.DevelopersWrite)]
    [ActionName("Create")]
    public async Task<IActionResult> CreateAsync(DeveloperRequest request, CancellationToken cancellationToken = default)
    {
        #region Create

        var result = await module.CreateDeveloperAsync(request, cancellationToken);

        if (result.IsFailure)
        {
            ModelState.AddModelError("", result.Message);

            return View(request);
        }

        TempData["WorkflowSuccess"] = $"{result.Message} Developer ID: {result.Data!.Id}.";

        return RedirectToAction("Index");

        #endregion
    }
}
