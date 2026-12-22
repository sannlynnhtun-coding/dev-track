using DevTrack.Features.Health;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevTrack.Api.Features.Health;

[ApiController, Route("health")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class HealthController(HealthModuleService module) : ControllerBase
{
    [AllowAnonymous, HttpGet]
    public async Task<ActionResult<HealthResponse>> GetAsync(CancellationToken cancellationToken)
    {
        #region Report that the API is running

        var result = await module.GetHealthAsync(cancellationToken);
        return Ok(result.Data);

        #endregion
    }
    [AllowAnonymous, HttpGet("/ready")]
    public async Task<IActionResult> ReadyAsync(CancellationToken cancellationToken)
    {
        var result = await module.CheckReadinessAsync(cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : StatusCode(StatusCodes.Status503ServiceUnavailable, new HealthResponse("not ready"));
    }
}
