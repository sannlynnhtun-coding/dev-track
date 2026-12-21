using DevTrack.Shared.Security;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;

namespace DevTrack.Api.Shared.Auth;

public class TokenSetup(
    IOptions<AccessTokenOptions> options,
    IHostEnvironment environment,
    ILogger<TokenSetup> logger)
{
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            #region Load the signing key before accepting requests

            var settings = options.Value;

            if (string.IsNullOrWhiteSpace(settings.SigningKey))
            {
                settings.SigningKey = await LoadSigningKeyAsync(settings.KeyFile, cancellationToken);
            }

            if (Convert.FromBase64String(settings.SigningKey).Length < SigningKeySize)
            {
                throw new InvalidOperationException("The JWT signing key must contain at least 32 random bytes encoded as Base64.");
            }

            logger.LogInformation("InitializeAsync => Token signing key is ready.");

            #endregion
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "InitializeAsync => Token setup failed.");
            throw;
        }
    }

    private const int SigningKeySize = 32;

    private async Task<string> LoadSigningKeyAsync(string keyFile, CancellationToken cancellationToken)
    {
        #region Keep the same random key across restarts

        var path = Path.IsPathRooted(keyFile) ? keyFile : Path.Combine(environment.ContentRootPath, keyFile);
        await using var stream = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite,
            FileShare.None, bufferSize: 4096, FileOptions.Asynchronous);
        byte[] key;

        if (stream.Length == 0)
        {
            key = RandomNumberGenerator.GetBytes(SigningKeySize);
            await stream.WriteAsync(key, cancellationToken);
            await stream.FlushAsync(cancellationToken);
        }
        else
        {
            if (stream.Length != SigningKeySize)
            {
                throw new InvalidOperationException("The local JWT signing key must contain exactly 32 bytes.");
            }

            key = new byte[SigningKeySize];
            await stream.ReadExactlyAsync(key, cancellationToken);
        }

        return Convert.ToBase64String(key);

        #endregion
    }
}
