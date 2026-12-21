using DevTrack.Features.Access.Auth;
using DevTrack.Shared.Security;
using DevTrack.Shared;
using DevTrack.WebApp.Shared.Http;

namespace DevTrack.WebApp.Features.Auth;

public sealed class LoginApiAction(IHttpClientFactory clientFactory, ILogger<LoginApiAction> logger)
{
    public async Task<Result<LoginResponse>> ExecuteAsync(
        LoginRequest request, CancellationToken cancellationToken)
    {
        logger.LogInformation("ExecuteAsync => LoginApiAction started.");
        try
        {
            #region Send the request and validate the response

            using var client = clientFactory.CreateClient(ApiClientBase.ClientName);
            using var response = await client.PostAsJsonAsync("api/auth/login", request, cancellationToken);
            var result = await AuthResponse.ReadAsync<LoginResponse>(
                response, "The API returned an empty login response.", cancellationToken);

            logger.LogInformation("ExecuteAsync => API request completed. StatusCode={StatusCode}, IsSuccess={IsSuccess}",
                (int)response.StatusCode, result.IsSuccess);

            if (result.IsSuccess && string.IsNullOrWhiteSpace(result.Data?.AccessToken))
            {
                logger.LogWarning("ExecuteAsync => Login response has no access token.");
                return Result<LoginResponse>.Failure("The API returned an invalid login response.", AuthErrorCodes.InvalidResponse);
            }

            if (result.ErrorCode == AuthErrorCodes.Unauthorized)
            {
                return Result<LoginResponse>.Failure("Invalid username or password.", result.ErrorCode);
            }

            return result;

            #endregion
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => Authentication API operation failed.");
            throw;
        }
    }
}
