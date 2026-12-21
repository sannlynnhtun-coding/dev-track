using DevTrack.Domain.Shared.Auth;
using DevTrack.Features.Access.Auth;
using DevTrack.Shared;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace DevTrack.Api.Shared.Auth;

public class TokenCheckHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory loggerFactory,
    UrlEncoder encoder,
    SessionService sessions)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, loggerFactory, encoder)
{
    public const string SchemeName = "Bearer";

    protected override async Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        #region Challenge with the bearer scheme

        Response.Headers.WWWAuthenticate = SchemeName;
        await base.HandleChallengeAsync(properties);

        #endregion
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        #region Read the bearer credential

        var headerResult = ReadBearerHeader();

        if (headerResult.IsFailure)
        {
            return AuthenticateResult.Fail(headerResult.Message);
        }

        var header = headerResult.Data;

        if (header is null)
        {
            return AuthenticateResult.NoResult();
        }

        #endregion

        #region Validate the bearer session

        var sessionResult = await sessions.ValidateAsync(header.Parameter!, Context.RequestAborted);

        if (sessionResult.IsFailure)
        {
            return AuthenticateResult.Fail("Invalid access session.");
        }

        #endregion

        #region Build the server-side principal

        var principal = BuildPrincipal(sessionResult.Data);
        return AuthenticateResult.Success(new AuthenticationTicket(principal, SchemeName));

        #endregion
    }

    private Result<AuthenticationHeaderValue?> ReadBearerHeader()
    {
        #region Read the optional bearer header

        if (!Request.Headers.ContainsKey("Authorization"))
        {
            return Result<AuthenticationHeaderValue?>.Success(null);
        }

        if (!AuthenticationHeaderValue.TryParse(Request.Headers.Authorization, out var header)
            || !header.Scheme.Equals(SchemeName, StringComparison.OrdinalIgnoreCase)
            || string.IsNullOrWhiteSpace(header.Parameter))
        {
            return Result<AuthenticationHeaderValue?>.Failure("Invalid authorization header.");
        }

        return Result<AuthenticationHeaderValue?>.Success(header);

        #endregion
    }

    private static ClaimsPrincipal BuildPrincipal(int userId)
    {
        #region Keep the internal identity on the server

        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, userId.ToString(CultureInfo.InvariantCulture))], SchemeName);
        return new ClaimsPrincipal(identity);

        #endregion
    }
}
