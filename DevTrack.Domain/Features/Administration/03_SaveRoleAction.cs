using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Features.TrainingManagement.Administration;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Administration;

public sealed class SaveRoleAction(DbConnectionFactory connections, ILogger<SaveRoleAction> logger)
{
    public async Task<Result> ExecuteAsync(SaveRoleRequest request, int actorId, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => SaveRole started.");
        try
        {
            if (request is null || string.IsNullOrWhiteSpace(request.RoleName) || request.RoleName.Length > 100
                || request.PermissionIds is null || request.PermissionIds.Distinct().Count() != request.PermissionIds.Count)
            {
                logger.LogWarning("ExecuteAsync => Invalid role name or permission selection.");
                return Result.Failure("Provide a role name and distinct permission IDs.");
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
            var permissions = await connection.ExecuteScalarAsync<int>(new CommandDefinition("SELECT COUNT(*) FROM TblPermissions WHERE Id IN @Ids;", new { Ids=request.PermissionIds }, transaction, cancellationToken: cancellationToken));
            var duplicate = await connection.ExecuteScalarAsync<bool>(new CommandDefinition("SELECT EXISTS(SELECT 1 FROM TblRoles WHERE RoleName=@RoleName AND Id<>@Id);", new { RoleName=request.RoleName.Trim(), request.Id }, transaction, cancellationToken: cancellationToken));
            var exists = request.Id == 0 || await connection.ExecuteScalarAsync<bool>(new CommandDefinition("SELECT EXISTS(SELECT 1 FROM TblRoles WHERE Id=@Id);", new { request.Id }, transaction, cancellationToken: cancellationToken));
            if (permissions != request.PermissionIds.Count || duplicate || !exists)
            {
                logger.LogWarning("ExecuteAsync => Role or permissions are unavailable.");
                return Result.Failure("Choose existing permissions and a unique role name.");
            }
            var roleId=request.Id;
            if (roleId == 0)
            {
                roleId=await connection.QuerySingleAsync<int>(new CommandDefinition("INSERT INTO TblRoles(RoleName) VALUES(@RoleName) RETURNING Id;", new { RoleName=request.RoleName.Trim() }, transaction, cancellationToken: cancellationToken));
            }
            else
            {
                await connection.ExecuteAsync(new CommandDefinition("UPDATE TblRoles SET RoleName=@RoleName WHERE Id=@Id;", new { Id=roleId, RoleName=request.RoleName.Trim() }, transaction, cancellationToken: cancellationToken));
            }
            await connection.ExecuteAsync(new CommandDefinition("DELETE FROM TblRolePermissions WHERE RoleId=@RoleId;", new { RoleId=roleId }, transaction, cancellationToken: cancellationToken));
            foreach (var permissionId in request.PermissionIds)
            {
                await connection.ExecuteAsync(new CommandDefinition("INSERT INTO TblRolePermissions(RoleId,PermissionId) VALUES(@RoleId,@PermissionId);", new { RoleId=roleId, PermissionId=permissionId }, transaction, cancellationToken: cancellationToken));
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
            logger.LogError(exception, "ExecuteAsync => SaveRole failed.");
            return Result.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
