using DevTrack.Api.Shared.Auth;
using DevTrack.Features.Access.Auth;
using DevTrack.Shared;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DevTrack.Api.Shared.Auth;

public class PermissionFilter(
    AuthModuleService module,
    ILogger<PermissionFilter> logger) : IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        try
        {
            #region Require a valid authenticated identity

            if (CheckAuthentication(context.HttpContext.User).IsFailure)
            {
                context.Result = new ChallengeResult();
                return;
            }

            var userIdResult = ReadUserId(context.HttpContext.User);

            if (userIdResult.IsFailure)
            {
                context.Result = new ForbidResult();
                return;
            }

            #endregion

            #region Check every required permission

            foreach (var permission in ReadRequiredPermissions(context))
            {
                var result = await CheckPermissionAsync(userIdResult.Data, permission, context.HttpContext.RequestAborted);

                if (result.IsFailure)
                {
                    context.Result = new ForbidResult();
                    logger.LogInformation("OnAuthorizationAsync => Required permission denied.");
                    return;
                }
            }

            logger.LogInformation("OnAuthorizationAsync => Required permissions granted.");

            #endregion
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "OnAuthorizationAsync => Permission evaluation failed.");
            throw;
        }
    }

    private static IEnumerable<string> ReadRequiredPermissions(AuthorizationFilterContext context)
    {
        #region Select the existing endpoint requirements

        var permissions = context.ActionDescriptor.EndpointMetadata
            .OfType<PermissionAttribute>()
            .Select(attribute => attribute.Permission);

        return permissions;

        #endregion
    }

    private async Task<Result> CheckPermissionAsync(int userId, string permission, CancellationToken contextCancellationToken)
    {
        #region Evaluate the current permission grant

        var hasPermission = (await module.GetPermissionsAsync(userId, contextCancellationToken)).Contains(permission, StringComparer.OrdinalIgnoreCase);

        if (!hasPermission)
        {
            return Result.Failure("The required permission is not granted.");
        }

        return Result.Success("The required permission is granted.");

        #endregion
    }

    private static Result CheckAuthentication(ClaimsPrincipal user)
    {
        #region Require the existing authenticated identity

        if (user.Identity?.IsAuthenticated != true)
        {
            return Result.Failure("An authenticated identity is required.");
        }

        return Result.Success("Identity authenticated.");

        #endregion
    }

    private static Result<int> ReadUserId(ClaimsPrincipal user)
    {
        #region Read the existing numeric identifier

        if (!int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
        {
            return Result<int>.Failure("The user identifier is missing or invalid.");
        }

        return Result<int>.Success(userId, "User identifier read.");

        #endregion
    }
}
