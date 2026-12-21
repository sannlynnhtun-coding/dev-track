using DevTrack.Features.Access.Auth;
using DevTrack.Shared.Security;
using DevTrack.Shared;
using DevTrack.WebApp.Shared.Http;

namespace DevTrack.WebApp.Features.Auth;

/// <summary>
/// Auth workflow:
/// 1. Login
/// 2. GetMe
/// 3. Logout
/// </summary>
public sealed class AuthModuleService(
    LoginApiAction login,
    MeApiAction me,
    LogoutApiAction logout)
{
    public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        return await login.ExecuteAsync(request, cancellationToken);
    }

    public async Task<Result<MeResponse>> GetMeAsync(CancellationToken cancellationToken)
    {
        return await me.ExecuteAsync(cancellationToken);
    }

    public async Task<Result> LogoutAsync(CancellationToken cancellationToken = default)
    {
        return await logout.ExecuteAsync(cancellationToken);
    }
}
