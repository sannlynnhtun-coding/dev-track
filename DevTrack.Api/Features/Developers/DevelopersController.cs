using DevTrack.Api.Shared.Auth;
using DevTrack.Shared.Security;
using DevTrack.Features.TrainingManagement.Developers;
using DevTrack.Shared;
using Microsoft.AspNetCore.Mvc;

namespace DevTrack.Api.Features.Developers;

[ApiController]
[Route("api/[controller]")]
public class DevelopersController(DevelopersModuleService module) : ControllerBase
{
    [HttpGet]
    [Permission(Permissions.DevelopersRead)]
    public async Task<IActionResult> GetDevelopersAsync(
        [FromQuery] PaginationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await module.GetDevelopersAsync(request, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [Permission(Permissions.DevelopersRead)]
    public async Task<IActionResult> GetDeveloperAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await module.GetDeveloperAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    [Permission(Permissions.DevelopersWrite)]
    public async Task<IActionResult> CreateDeveloperAsync(
        DeveloperRequest request,
        CancellationToken cancellationToken)
    {
        var result = await module.CreateDeveloperAsync(request, cancellationToken);
        return Ok(result);
    }
}
