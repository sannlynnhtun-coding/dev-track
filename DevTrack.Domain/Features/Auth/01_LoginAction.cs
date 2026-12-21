using DevTrack.Domain.Shared.Auth;
using DevTrack.Database.Entities;
using DevTrack.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.Access.Auth;

public sealed class LoginAction(DevTrackDbContext db, SessionService sessions, ILogger<LoginAction> logger)
{
    public async Task<Result<LoginResponse>> ExecuteAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => Login started.");
        try
        {
            if (request is null || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrEmpty(request.Password))
            {
                logger.LogWarning("ExecuteAsync => Login credentials are required.");
                return Result<LoginResponse>.Failure("Invalid username or password.", DevTrack.Shared.Security.AuthErrorCodes.InvalidRequest);
            }

            var user = await db.TblUsers.SingleOrDefaultAsync(user => user.Username == request.Username && user.IsActive, cancellationToken);
            if (user is null || !PasswordHash.VerifyPassword(request.Password, user.PasswordHash))
            {
                logger.LogWarning("ExecuteAsync => Login credentials rejected.");
                return Result<LoginResponse>.Failure("Invalid username or password.", DevTrack.Shared.Security.AuthErrorCodes.Unauthorized);
            }

            var token = await sessions.CreateAsync(user.Id, cancellationToken);
            logger.LogInformation("ExecuteAsync => Login completed. UserId={UserId}", user.Id);
            return Result<LoginResponse>.Success(new LoginResponse(token));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => Login failed.");
            throw;
        }
    }
}
