using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Administration;

public sealed class GetAdministrationAction(DbConnectionFactory connections, ILogger<GetAdministrationAction> logger)
{
    public async Task<Result<AdministrationPage>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => GetAdministration started.");
        try
        {
            await using var connection = connections.CreateConnection();
            using var results = await connection.QueryMultipleAsync(new CommandDefinition(DatabaseQueries.Get("GetAdministration"), cancellationToken: cancellationToken));
            var users = (await results.ReadAsync<DevTrack.Database.Entities.TblUsers>()).ToList();
            var roles = (await results.ReadAsync<DevTrack.Database.Entities.TblRoles>()).ToList();
            var permissions = (await results.ReadAsync<DevTrack.Database.Entities.TblPermissions>()).ToList();
            var grants = (await results.ReadAsync<DevTrack.Database.Entities.TblRolePermissions>()).ToList();
            logger.LogInformation("ExecuteAsync => Administration data loaded.");
            return Result<AdministrationPage>.Success(new AdministrationPage
            {
                Users=users.Select(user=>new UserResponse { Id=user.Id, Username=user.Username, DisplayName=user.DisplayName, RoleId=user.RoleId, IsActive=user.IsActive }).ToList(),
                Roles=roles.Select(role=>new RoleResponse { Id=role.Id, RoleName=role.RoleName, PermissionIds=grants.Where(grant=>grant.RoleId==role.Id).Select(grant=>grant.PermissionId).ToList() }).ToList(),
                Permissions=permissions.Select(permission=>new PermissionResponse { Id=permission.Id, PermissionName=permission.PermissionName }).ToList()
            });
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => GetAdministration failed.");
            logger.LogInformation("ExecuteAsync => Administration data loaded.");
            return Result<AdministrationPage>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
