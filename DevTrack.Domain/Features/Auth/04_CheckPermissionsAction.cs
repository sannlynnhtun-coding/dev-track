using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.Access.Auth;

public sealed class CheckPermissionsAction(GetPermissionsAction permissions, ILogger<CheckPermissionsAction> logger)
{
    public async Task<Result<PermissionCheckResponse>> ExecuteAsync(
        int userId,
        PermissionCheckRequest request,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => Permission check started.");
        try
        {
            if (request?.RequiredPermissions is null || request.RequiredPermissions.Any(string.IsNullOrWhiteSpace))
            {
                logger.LogWarning("ExecuteAsync => Invalid permission requirements.");
                return Result<PermissionCheckResponse>.Failure("Choose valid permission requirements.", DevTrack.Shared.Security.AuthErrorCodes.InvalidRequest);
            }

            var grants = await permissions.ExecuteAsync(userId, cancellationToken);
            var isAllowed = request.RequiredPermissions.All(permission => grants.Contains(permission, StringComparer.OrdinalIgnoreCase));
            logger.LogInformation("ExecuteAsync => Permission check completed. IsAllowed={IsAllowed}", isAllowed);
            return Result<PermissionCheckResponse>.Success(new PermissionCheckResponse(isAllowed));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => Permission check failed.");
            throw;
        }
    }
}
