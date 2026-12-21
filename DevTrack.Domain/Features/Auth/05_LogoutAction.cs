using DevTrack.Domain.Shared.Auth;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.Access.Auth;

public sealed class LogoutAction(SessionService sessions, ILogger<LogoutAction> logger)
{
    public async Task<Result> ExecuteAsync(string token, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => Logout started.");
        try
        {
            var result = await sessions.RevokeAsync(token, cancellationToken);
            logger.LogInformation("ExecuteAsync => Logout completed. IsSuccess={IsSuccess}", result.IsSuccess);
            return result;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => Logout failed.");
            throw;
        }
    }
}
