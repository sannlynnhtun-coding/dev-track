using DevTrack.WebApp.Shared.Auth;
using DevTrack.Shared.Security;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace DevTrack.WebApp.Features.Dashboard;

public class HomeController(DashboardModuleService module) : Controller
{
    [Permission(Permissions.DashboardRead)]
    [ActionName("Index")]
    public async Task<IActionResult> IndexAsync(CancellationToken cancellationToken = default)
    {
        #region Index

        var result = await module.GetDashboardDataAsync(cancellationToken);


        if (result.IsFailure)
        {
            var failureView = View("WorkflowFailure", result.Message);
            failureView.StatusCode = 400;

            return failureView;
        }

        return View(result.Data);

        #endregion
    }

    [Permission(Permissions.DashboardRead)]
    [ActionName("Download")]
    public async Task<IActionResult> DownloadAsync(CancellationToken cancellationToken = default)
    {
        var result = await module.DownloadDashboardAsync(cancellationToken);
        if (result.IsFailure)
        {
            var failureView = View("WorkflowFailure", result.Message);
            failureView.StatusCode = StatusCodes.Status400BadRequest;
            return failureView;
        }

        return File(result.Data!.Content, "text/csv", result.Data.FileName);
    }

    [Permission(Permissions.DashboardRead)]
    public IActionResult Privacy()
    {
        #region Privacy

        return View();

        #endregion
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        #region Error

        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });

        #endregion
    }

}
