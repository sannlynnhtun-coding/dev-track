using DevTrack.Shared;

namespace DevTrack.Features.Access.Auth;

/// <summary>
/// Auth workflow:
/// 1. Login
/// 2. GetMe
/// 3. GetPermissions
/// 4. CheckPermissions
/// 5. Logout
/// </summary>
public sealed class AuthModuleService(
    LoginAction login,
    GetMeAction getMe,
    GetPermissionsAction getPermissions,
    CheckPermissionsAction checkPermissions,
    LogoutAction logout)
{
    public async Task<Result<LoginResponse>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        return await login.ExecuteAsync(request, cancellationToken);
    }

    public async Task<Result<MeResponse>> GetMeAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await getMe.ExecuteAsync(userId, cancellationToken);
    }

    public async Task<string[]> GetPermissionsAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await getPermissions.ExecuteAsync(userId, cancellationToken);
    }

    public async Task<Result<PermissionCheckResponse>> CheckPermissionsAsync(
        int userId,
        PermissionCheckRequest request,
        CancellationToken cancellationToken = default)
    {
        return await checkPermissions.ExecuteAsync(userId, request, cancellationToken);
    }

    public async Task<Result> LogoutAsync(string token, CancellationToken cancellationToken = default)
    {
        return await logout.ExecuteAsync(token, cancellationToken);
    }
}
