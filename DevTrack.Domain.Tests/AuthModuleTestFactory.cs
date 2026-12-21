using DevTrack.Database.Entities;
using DevTrack.Domain.Shared.Auth;
using DevTrack.Domain.Shared.Database;
using DevTrack.Features.Access.Auth;
using DevTrack.Shared.Security;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace DevTrack.Domain.Tests;

internal static class AuthModuleTestFactory
{
    public static AuthModuleService Create(DevTrackDbContext db)
    {
        var connections = new DbConnectionFactory(db);
        var sessions = new SessionService(db, Options.Create(new AccessTokenOptions
        {
            SigningKey = AuthTestSettings.SigningKey, ExpiresMinutes = 480
        }), NullLogger<SessionService>.Instance);
        var permissions = new GetPermissionsAction(connections, NullLogger<GetPermissionsAction>.Instance);
        return new AuthModuleService(
            new LoginAction(db, sessions, NullLogger<LoginAction>.Instance),
            new GetMeAction(connections, NullLogger<GetMeAction>.Instance),
            permissions,
            new CheckPermissionsAction(permissions, NullLogger<CheckPermissionsAction>.Instance),
            new LogoutAction(sessions, NullLogger<LogoutAction>.Instance));
    }
}
