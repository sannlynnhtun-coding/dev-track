using DevTrack.Domain.Shared.Auth;
using System.Security.Claims;
using DevTrack.Features.Access.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevTrack.Api.Features.Auth;

[ApiController, Route("api/auth")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class AuthController(
    AuthModuleService module,
    ILogger<AuthController> logger) : ControllerBase
{
    [AllowAnonymous, HttpPost("login")]
    public async Task<IActionResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await module.LoginAsync(request, cancellationToken);
            if (result.IsFailure)
            {
                return result.ErrorCode switch
                {
                    DevTrack.Shared.Security.AuthErrorCodes.InvalidRequest => BadRequest(),
                    DevTrack.Shared.Security.AuthErrorCodes.Unauthorized => Unauthorized(),
                    _ => StatusCode(StatusCodes.Status500InternalServerError)
                };
            }

            return Ok(result.Data);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "LoginAsync => Operation failed.");
            throw;
        }
    }

    [HttpPost("logout")]
    public async Task<IActionResult> LogoutAsync(CancellationToken cancellationToken)
    {
        #region Revoke the authenticated session

        var header = System.Net.Http.Headers.AuthenticationHeaderValue.Parse(Request.Headers.Authorization.ToString());
        var result = await module.LogoutAsync(header.Parameter!, cancellationToken);
        return result.IsSuccess ? NoContent() : StatusCode(StatusCodes.Status500InternalServerError);

        #endregion
    }

    [HttpPost("permission-check")]
    public async Task<ActionResult<PermissionCheckResponse>> CheckPermissionsAsync(
        PermissionCheckRequest request, CancellationToken cancellationToken)
    {
        try
        {
            #region Validate the permission check request

            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            {
                return Unauthorized();
            }

            #endregion

            #region Evaluate current grants without returning them

            var result = await module.CheckPermissionsAsync(userId, request, cancellationToken);
            if (result.IsFailure)
            {
                logger.LogWarning("CheckPermissionsAsync => Permission check stopped. Reason={Reason}", result.Message);
                return result.ErrorCode == DevTrack.Shared.Security.AuthErrorCodes.InvalidRequest
                    ? BadRequest() : StatusCode(StatusCodes.Status500InternalServerError);
            }

            return Ok(result.Data);

            #endregion
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "CheckPermissionsAsync => Permission check failed.");
            throw;
        }
    }
}
