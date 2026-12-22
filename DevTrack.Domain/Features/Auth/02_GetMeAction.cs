using System.Data;
using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.Access.Auth;

public sealed class GetMeAction(DbConnectionFactory connections, ILogger<GetMeAction> logger)
{
    public async Task<Result<MeResponse>> ExecuteAsync(int userId, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => Profile lookup started.");
        try
        {
            await using var connection = connections.CreateConnection();
            using var results = await connection.QueryMultipleAsync(new CommandDefinition(
                DatabaseQueries.Get("GetMe"), new { UserId = userId }, commandType: CommandType.Text, cancellationToken: cancellationToken));
            var profile = await results.ReadSingleOrDefaultAsync<Profile>();
            if (profile is null)
            {
                logger.LogWarning("ExecuteAsync => Active profile not found.");
                return Result<MeResponse>.Failure("The current user is no longer active.");
            }

            var permissions = (await results.ReadAsync<string>()).ToArray();
            logger.LogInformation("ExecuteAsync => Profile lookup completed.");
            return Result<MeResponse>.Success(new MeResponse(profile.UserId, profile.Username, profile.DisplayName, profile.Role, permissions));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => Profile lookup failed.");
            throw;
        }
    }

}
