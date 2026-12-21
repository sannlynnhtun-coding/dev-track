using DevTrack.Shared;
using DevTrack.WebApp.Shared.Http;

namespace DevTrack.WebApp.Features.Auth;

public sealed class LogoutApiAction(IHttpClientFactory clientFactory, ILogger<LogoutApiAction> logger)
{
    public async Task<Result> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => LogoutApiAction started.");
        try
        {
            #region Revoke the API session

            using var client = clientFactory.CreateClient(ApiClientBase.ClientName);
            using var response = await client.PostAsync("api/auth/logout", null, cancellationToken);
            var result = AuthResponse.CheckStatus(response);

            logger.LogInformation("ExecuteAsync => API sign out completed. StatusCode={StatusCode}, IsSuccess={IsSuccess}",
                (int)response.StatusCode, result.IsSuccess);

            return result;

            #endregion
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => API sign out failed.");
            throw;
        }
    }
}
