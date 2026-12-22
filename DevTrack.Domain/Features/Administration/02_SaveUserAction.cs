using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Features.TrainingManagement.Administration;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Administration;

public sealed class SaveUserAction(DbConnectionFactory connections, ILogger<SaveUserAction> logger)
{
    public async Task<Result> ExecuteAsync(SaveUserRequest request, int actorId, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => SaveUser started.");
        try
        {
            if (request is null || string.IsNullOrWhiteSpace(request.Username) || request.Username.Length > 150
                || request.Username.Any(char.IsControl) || string.IsNullOrWhiteSpace(request.DisplayName) || request.DisplayName.Length > 150
                || (request.Id == 0 && string.IsNullOrEmpty(request.Password))
                || (!string.IsNullOrEmpty(request.Password) && request.Password.Length is < 8 or > 256))
            {
                logger.LogWarning("ExecuteAsync => Invalid user details or password length.");
                return Result.Failure("Provide valid names, a role, and a password of 8–256 characters for new accounts or password resets.");
            }
            await using var connection = connections.CreateConnection();
            await connection.OpenAsync(cancellationToken);
            await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
            var authorized = await connection.ExecuteScalarAsync<bool>(new CommandDefinition(DatabaseQueries.Get("CanManage"), new { ActorId=actorId }, transaction, cancellationToken: cancellationToken));
            if (!authorized)
            {
                logger.LogWarning("ExecuteAsync => Administration permission is required.");
                return Result.Failure("Administration permission is required.");
            }
            var roleExists = await connection.ExecuteScalarAsync<bool>(new CommandDefinition("SELECT EXISTS(SELECT 1 FROM TblRoles WHERE Id=@RoleId);", new { request.RoleId }, transaction, cancellationToken: cancellationToken));
            var duplicate = await connection.ExecuteScalarAsync<bool>(new CommandDefinition("SELECT EXISTS(SELECT 1 FROM TblUsers WHERE Username=@Username AND Id<>@Id);", new { Username=request.Username.Trim(), request.Id }, transaction, cancellationToken: cancellationToken));
            var existing = request.Id == 0 ? null : await connection.QuerySingleOrDefaultAsync<DevTrack.Database.Entities.TblUsers>(new CommandDefinition("SELECT * FROM TblUsers WHERE Id=@Id;", new { request.Id }, transaction, cancellationToken: cancellationToken));
            if (!roleExists || duplicate || (request.Id != 0 && existing is null))
            {
                logger.LogWarning("ExecuteAsync => User, role, or unique username is invalid.");
                return Result.Failure("Choose an existing role and a unique username for an existing or new user.");
            }
            var passwordHash = string.IsNullOrEmpty(request.Password) ? existing!.PasswordHash
                : DevTrack.Domain.Shared.Auth.PasswordHash.HashPassword(request.Password);
            var sql = request.Id == 0
                ? "INSERT INTO TblUsers(Username,DisplayName,RoleId,IsActive,PasswordHash) VALUES(@Username,@DisplayName,@RoleId,@IsActive,@PasswordHash);"
                : "UPDATE TblUsers SET Username=@Username,DisplayName=@DisplayName,RoleId=@RoleId,IsActive=@IsActive,PasswordHash=@PasswordHash WHERE Id=@Id;";
            await connection.ExecuteAsync(new CommandDefinition(sql,
                new { request.Id, Username=request.Username.Trim(), DisplayName=request.DisplayName.Trim(), request.RoleId, request.IsActive, PasswordHash=passwordHash }, transaction, cancellationToken: cancellationToken));
            if (request.Id > 0 && (!request.IsActive || !string.IsNullOrEmpty(request.Password)))
            {
                await connection.ExecuteAsync(new CommandDefinition("UPDATE TblAccessSessions SET IsRevoked=1 WHERE UserId=@Id;", new { request.Id }, transaction, cancellationToken: cancellationToken));
            }
            var managers = await connection.ExecuteScalarAsync<int>(new CommandDefinition(DatabaseQueries.Get("GetManagerCount"), transaction: transaction, cancellationToken: cancellationToken));
            if (managers == 0)
            {
                logger.LogWarning("ExecuteAsync => Change would remove the last active administrator.");
                return Result.Failure("Keep at least one active user with administration permission.");
            }
            await transaction.CommitAsync(cancellationToken);
            logger.LogInformation("ExecuteAsync => Administration change saved.");
            return Result.Success("Changes saved.");
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => SaveUser failed.");
            return Result.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
