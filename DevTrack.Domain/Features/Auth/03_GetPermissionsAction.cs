using System.Data;
using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.Access.Auth;

public sealed class GetPermissionsAction(DbConnectionFactory connections, ILogger<GetPermissionsAction> logger)
{
    public async Task<string[]> ExecuteAsync(int userId, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => Permission lookup started.");
        try
        {
            await using var connection = connections.CreateConnection();
            var permissions = await connection.QueryAsync<string>(new CommandDefinition(
                DatabaseQueries.Get("GetUserPermissions"), new { UserId = userId }, commandType: CommandType.Text, cancellationToken: cancellationToken));
            logger.LogInformation("ExecuteAsync => Permission lookup completed.");
            return permissions.ToArray();
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => Permission lookup failed.");
            throw;
        }
    }
}
