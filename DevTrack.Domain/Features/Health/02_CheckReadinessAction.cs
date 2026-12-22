using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.Health;

public sealed class CheckReadinessAction(DbConnectionFactory connections, ILogger<CheckReadinessAction> logger)
{
    public async Task<Result<HealthResponse>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection=connections.CreateConnection();
            await connection.OpenAsync(cancellationToken);
            var version=await connection.ExecuteScalarAsync<int>(new CommandDefinition("PRAGMA user_version;", cancellationToken:cancellationToken));
            if (version != DatabaseSchema.CurrentVersion)
            {
                logger.LogWarning("ExecuteAsync => Database schema is not ready.");
                return Result<HealthResponse>.Failure("Not ready.");
            }
            await connection.ExecuteScalarAsync<int>(new CommandDefinition("SELECT COUNT(*) FROM TblUsers;", cancellationToken:cancellationToken));
            logger.LogInformation("ExecuteAsync => Database readiness check completed.");
            return Result<HealthResponse>.Success(new HealthResponse("ready"));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception,"ExecuteAsync => Database readiness check failed.");
            return Result<HealthResponse>.Failure("Not ready.");
        }
    }
}
