using DevTrack.Api.Shared.Auth;
using DevTrack.Shared.Security;
using DevTrack.Features.TrainingManagement.Dashboard;
using Microsoft.AspNetCore.Mvc;

namespace DevTrack.Api.Features.Dashboard;

[ApiController]
[Route("api/[controller]")]
public class DashboardController(DashboardModuleService module) : ControllerBase
{
    [HttpGet]
    [Permission(Permissions.DashboardRead)]
    public async Task<IActionResult> GetDashboardAsync(
        CancellationToken cancellationToken)
    {
        var result = await module.GetDashboardAsync(cancellationToken);
        return Ok(result);
    }

    [HttpGet("report")]
    [Permission(Permissions.DashboardRead)]
    public async Task<IActionResult> GetDashboardReportAsync(
        CancellationToken cancellationToken)
    {
        var result = await module.GetDashboardReportAsync(cancellationToken);
        return Ok(result);
    }
}
