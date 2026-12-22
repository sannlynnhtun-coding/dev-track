using System.Security.Claims;
using DevTrack.Features.TrainingManagement.Administration;
using DevTrack.Api.Shared.Auth;
using DevTrack.Shared.Security;
using Microsoft.AspNetCore.Mvc;

namespace DevTrack.Api.Features.Administration;

[ApiController, Route("api/administration"), Permission(Permissions.AdministrationManage)]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class AdministrationController(AdministrationModuleService module) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAsync(CancellationToken cancellationToken)
    {
        return Ok(await module.GetAdministrationAsync(cancellationToken));
    }
    [HttpPost("users")]
    public async Task<IActionResult> SaveUserAsync(SaveUserRequest request, CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out var actorId))
        {
            return Unauthorized();
        }
        return Ok(await module.SaveUserAsync(request,actorId,cancellationToken));
    }
    [HttpPost("roles")]
    public async Task<IActionResult> SaveRoleAsync(SaveRoleRequest request, CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out var actorId))
        {
            return Unauthorized();
        }
        return Ok(await module.SaveRoleAsync(request,actorId,cancellationToken));
    }
}
