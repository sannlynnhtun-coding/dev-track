using Microsoft.AspNetCore.Authentication;
using System.Net.Http.Headers;

namespace DevTrack.WebApp.Shared.Auth;

public class TokenSendHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor httpContextAccessor;
    private readonly ILogger<TokenSendHandler> logger;

    public TokenSendHandler(
        IHttpContextAccessor httpContextAccessor,
        ILogger<TokenSendHandler> logger)
    {
        #region Store forwarding dependencies

        this.httpContextAccessor = httpContextAccessor;
        this.logger = logger;

        #endregion
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        try
        {
            #region Attach the optional bearer credential and forward the request

            var token = await ReadAccessTokenAsync();
            var header = PrepareAuthorizationHeader(token);

            if (header is not null)
            {
                request.Headers.Authorization = header;
            }

            var response = await base.SendAsync(request, cancellationToken);
            logger.LogInformation("SendAsync => API request forwarded. StatusCode={StatusCode}", (int)response.StatusCode);

            return response;

            #endregion
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "SendAsync => API request forwarding failed.");

            throw;
        }
    }

    private async Task<string?> ReadAccessTokenAsync()
    {
        #region Read the optional credential from the protected cookie

        var context = httpContextAccessor.HttpContext;
        return context is null ? null : await context.GetTokenAsync("access_token");

        #endregion
    }

    private static AuthenticationHeaderValue? PrepareAuthorizationHeader(string? token)
    {
        #region Preserve an existing header when no stored token is available

        return string.IsNullOrWhiteSpace(token) ? null : new AuthenticationHeaderValue("Bearer", token);

        #endregion
    }
}
