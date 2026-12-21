using DevTrack.Features.Access.Auth;
using DevTrack.Shared.Security;
using DevTrack.Shared;
using DevTrack.WebApp.Shared.Http;

namespace DevTrack.WebApp.Features.Auth;

public sealed class MeApiAction(IHttpClientFactory clientFactory, ILogger<MeApiAction> logger)
{
    public async Task<Result<MeResponse>> ExecuteAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("ExecuteAsync => MeApiAction started.");
        try
        {
            #region Request the current user and validate the response

            using var client = clientFactory.CreateClient(ApiClientBase.ClientName);
            using var response = await client.GetAsync("me", cancellationToken);
            var result = await AuthResponse.ReadAsync<MeResponse>(
                response, "The API returned an empty current user response.", cancellationToken);

            if (result.IsSuccess && !IsValidUser(result.Data!))
            {
                result = Result<MeResponse>.Failure("The API returned invalid current user details.",
                    AuthErrorCodes.InvalidResponse);
            }

            logger.LogInformation("ExecuteAsync => Current user request completed. StatusCode={StatusCode}, IsSuccess={IsSuccess}",
                (int)response.StatusCode, result.IsSuccess);

            return result;

            #endregion
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => Current user request failed.");
            throw;
        }
    }

    private static bool IsValidUser(MeResponse user)
    {
        #region Reject incomplete profile or permission data

        return user.UserId > 0
            && !string.IsNullOrWhiteSpace(user.Username)
            && user.DisplayName is not null
            && !string.IsNullOrWhiteSpace(user.Role)
            && user.Permissions is not null
            && user.Permissions.All(permission => !string.IsNullOrWhiteSpace(permission));

        #endregion
    }
}
