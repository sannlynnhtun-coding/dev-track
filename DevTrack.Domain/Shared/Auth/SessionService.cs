using DevTrack.Domain.Shared.Database;
using Dapper;
using DevTrack.Database.Entities;
using DevTrack.Shared.Security;
using DevTrack.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Text;

namespace DevTrack.Domain.Shared.Auth;

public sealed class SessionService(
    DevTrackDbContext db,
    IOptions<AccessTokenOptions> options,
    ILogger<SessionService> logger)
{
    public async Task<string> CreateAsync(int userId, CancellationToken cancellationToken = default)
    {
        try
        {
            #region Generate and persist the session

            var token = GenerateToken();
            await StoreSessionAsync(token, userId, cancellationToken);

            logger.LogInformation("CreateAsync => Access session created.");
            return token;

            #endregion
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "CreateAsync => Session creation failed.");
            throw;
        }
    }

    public async Task<Result<int>> ValidateAsync(string token, CancellationToken cancellationToken = default)
    {
        try
        {
            #region Resolve the active session and current identity

            var result = await FindSessionUserIdAsync(token, cancellationToken);

            logger.LogInformation("ValidateAsync => Access session checked. IsValid={IsValid}", result.IsSuccess);

            return result;

            #endregion
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ValidateAsync => Session validation failed.");
            throw;
        }
    }

    public async Task<Result> RevokeAsync(string token, CancellationToken cancellationToken = default)
    {
        try
        {
            #region Revoke the session

            var result = await RevokeSessionAsync(token, cancellationToken);

            logger.LogInformation("RevokeAsync => Session revocation checked. IsSuccess={IsSuccess}", result.IsSuccess);

            return result;

            #endregion
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "RevokeAsync => Session revocation failed.");
            throw;
        }
    }


    private static string HashToken(string token)
    {
        #region Compute the one-way token digest

        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

        #endregion
    }

    private async Task StoreSessionAsync(string token, int userId, CancellationToken cancellationToken)
    {
        #region Persist only the token hash and session metadata

        db.TblAccessSessions.Add(new TblAccessSessions
        {
            TokenHash = HashToken(token),
            UserId = userId,
            ExpiresAtUtc = DateTime.UtcNow.AddMinutes(options.Value.ExpiresMinutes)
        });
        await db.SaveChangesAsync(cancellationToken);

        #endregion
    }

    private async Task<Result<int>> FindSessionUserIdAsync(string token, CancellationToken cancellationToken)
    {
        #region Resolve a valid session and current active user

        if (!IsValidToken(token))
        {
            return Result<int>.Failure("Invalid access token.");
        }

        var tokenHash = HashToken(token);
        var now = DateTime.UtcNow;
        await using var connection = new DevTrack.Domain.Shared.Database.DbConnectionFactory(db).CreateConnection();
        var userId = await connection.QuerySingleOrDefaultAsync<int?>(new CommandDefinition(
            DatabaseQueries.Get("GetSessionUser"), new { TokenHash = tokenHash, Now = now },
            commandType: CommandType.Text, cancellationToken: cancellationToken));

        if (userId is null)
        {
            return Result<int>.Failure("Invalid access session.");
        }

        return Result<int>.Success(userId.Value);

        #endregion
    }

    private async Task<Result> RevokeSessionAsync(string token, CancellationToken cancellationToken)
    {
        #region Revoke the matching session

        if (string.IsNullOrWhiteSpace(token))
        {
            return Result.Failure("An access token is required.");
        }

        var tokenHash = HashToken(token);
        var session = await db.TblAccessSessions.SingleOrDefaultAsync(
            session => session.TokenHash == tokenHash, cancellationToken);

        if (session is not null)
        {
            session.IsRevoked = true;
            await db.SaveChangesAsync(cancellationToken);
        }

        return Result.Success();

        #endregion
    }


    private const int SessionIdSize = 32;
    private const int EncodedSessionIdLength = 43;
    private const int MaximumTokenLength = 2048;
    private const string SessionIdClaim = "sid";

    private string GenerateToken()
    {
        #region Sign a JWT containing only a random session identifier

        var sessionId = Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(SessionIdSize));
        var credentials = new SigningCredentials(GetSigningKey(), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(new JwtHeader(credentials), new JwtPayload
        {
            [SessionIdClaim] = sessionId
        });
        return new JwtSecurityTokenHandler().WriteToken(token);

        #endregion
    }

    private bool IsValidToken(string token)
    {
        #region Validate the signature and the single allowed claim

        if (string.IsNullOrWhiteSpace(token) || token.Length > MaximumTokenLength)
        {
            return false;
        }

        var handler = new JwtSecurityTokenHandler();

        if (!handler.CanReadToken(token))
        {
            return false;
        }

        try
        {
            // This session JWT has no identity, issuer, audience, or lifetime claims.
            // The database lookup enforces the exact token, expiration, revocation, and active user.
            handler.ValidateToken(token, new TokenValidationParameters
            {
                RequireSignedTokens = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = GetSigningKey(),
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                ValidTypes = ["JWT"],
                ValidateIssuer = false,
                ValidateAudience = false,
                RequireAudience = false,
                ValidateLifetime = false,
                RequireExpirationTime = false
            }, out var validatedToken);

            if (validatedToken is not JwtSecurityToken jwt || jwt.Payload.Count != 1
                || !jwt.Payload.TryGetValue(SessionIdClaim, out var value) || value is not string sessionId)
            {
                return false;
            }

            return sessionId.Length == EncodedSessionIdLength && sessionId.All(character =>
                char.IsAsciiLetterOrDigit(character) || character == '-' || character == '_');
        }
        catch (SecurityTokenException)
        {
            return false;
        }
        catch (ArgumentException)
        {
            return false;
        }

        #endregion
    }

    private SymmetricSecurityKey GetSigningKey()
    {
        #region Use the server's configured signing key

        return new SymmetricSecurityKey(Convert.FromBase64String(options.Value.SigningKey));

        #endregion
    }
}
