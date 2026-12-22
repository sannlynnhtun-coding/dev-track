using Microsoft.Data.Sqlite;
using DevTrack.Domain.Shared.Database;
using DevTrack.Domain.Shared.Auth;
using DevTrack.Database.Entities;
using DevTrack.Features.Access.Auth;
using DevTrack.Shared.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DevTrack.Domain;

public class DatabaseSetup(DevTrackDbContext db, ILogger<DatabaseSetup> logger)
{
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            #region Verify the database and add missing startup data

            await PrepareDatabaseFileAsync(cancellationToken);

            if (!await db.Database.CanConnectAsync(cancellationToken))
            {
                throw new InvalidOperationException("The local database is unavailable. Restore database/devtrack.seed.db before startup.");
            }
            await db.Database.OpenConnectionAsync(cancellationToken);
            try
            {
                await using var command = db.Database.GetDbConnection().CreateCommand();
                command.CommandText = "PRAGMA user_version;";
                if (Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)) != DatabaseSchema.CurrentVersion)
                {
                    throw new InvalidOperationException("Run python database/manage.py upgrade on the stopped runtime database before startup.");
                }
            }
            finally
            {
                await db.Database.CloseConnectionAsync();
            }
            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

            await AddPermissionsAsync(cancellationToken);
            await AddDefaultUsersAsync(cancellationToken);
            await DbInitializer.InitializeAsync(db, cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            logger.LogInformation("InitializeAsync => Database setup completed.");

            #endregion
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "InitializeAsync => Database setup failed.");
            throw;
        }
    }

    private async Task PrepareDatabaseFileAsync(CancellationToken cancellationToken)
    {
        var settings = new SqliteConnectionStringBuilder(db.Database.GetConnectionString());
        if (settings.DataSource == ":memory:" || File.Exists(settings.DataSource))
        {
            return;
        }

        var seedPath = Path.Combine(AppContext.BaseDirectory, "Data", "devtrack.seed.db");
        var directory = Path.GetDirectoryName(Path.GetFullPath(settings.DataSource))!;
        Directory.CreateDirectory(directory);
        var temporaryPath = Path.Combine(directory, $".{Guid.NewGuid():N}.db");
        try
        {
            await using (var source = File.OpenRead(seedPath))
            await using (var destination = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                await source.CopyToAsync(destination, cancellationToken);
            }
            cancellationToken.ThrowIfCancellationRequested();
            File.Move(temporaryPath, settings.DataSource);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }

    private async Task AddPermissionsAsync(CancellationToken cancellationToken)
    {
        #region Add missing permission definitions

        var existingNames = await db.TblPermissions.Select(permission => permission.PermissionName)
            .ToListAsync(cancellationToken);

        foreach (var name in Permissions.All.Except(existingNames))
        {
            var permission = new TblPermissions { PermissionName = name };
            db.TblPermissions.Add(permission);
            await db.SaveChangesAsync(cancellationToken);
            var adminRole = await db.TblRoles.SingleOrDefaultAsync(role => role.RoleName == "Admin", cancellationToken);
            if (adminRole is not null)
            {
                db.TblRolePermissions.Add(new TblRolePermissions { RoleId = adminRole.Id, PermissionId = permission.Id });
            }
            if (name is Permissions.AssignmentsRecord or Permissions.LeavesRequest)
            {
                var staffRole = await db.TblRoles.SingleOrDefaultAsync(role => role.RoleName == "Staff", cancellationToken);
                if (staffRole is not null)
                {
                    db.TblRolePermissions.Add(new TblRolePermissions { RoleId = staffRole.Id, PermissionId = permission.Id });
                }
            }
        }

        await db.SaveChangesAsync(cancellationToken);

        #endregion
    }

    private async Task AddDefaultUsersAsync(CancellationToken cancellationToken)
    {
        #region Create the requested accounts without changing existing users

        await AddUserAsync(new LoginRequest("admin", "admin@123"), "Admin", Permissions.All, cancellationToken);
        string[] staffPermissions =
        [
            Permissions.DashboardRead,
            Permissions.BatchesRead,
            Permissions.DevelopersRead,
            Permissions.TrainingRead,
            Permissions.AssignmentsRecord,
            Permissions.LeavesRequest
        ];
        await AddUserAsync(new LoginRequest("staff", "staff@123"), "Staff", staffPermissions, cancellationToken);

        #endregion
    }

    private async Task AddUserAsync(LoginRequest account, string roleName,
        string[] permissions, CancellationToken cancellationToken)
    {
        #region Add only a missing account and its initial role

        if (await db.TblUsers.AnyAsync(user => user.Username == account.Username, cancellationToken))
        {
            return;
        }

        var role = await db.TblRoles.SingleOrDefaultAsync(role => role.RoleName == roleName, cancellationToken);

        if (role is null)
        {
            role = new TblRoles { RoleName = roleName };
            db.TblRoles.Add(role);
            await db.SaveChangesAsync(cancellationToken);
            foreach (var permissionName in permissions)
            {
                var permission = await db.TblPermissions.SingleAsync(
                    permission => permission.PermissionName == permissionName, cancellationToken);
                db.TblRolePermissions.Add(new TblRolePermissions { RoleId = role.Id, PermissionId = permission.Id });
            }
        }

        db.TblUsers.Add(new TblUsers
        {
            Username = account.Username,
            DisplayName = roleName,
            PasswordHash = PasswordHash.HashPassword(account.Password),
            RoleId = role.Id,
            IsActive = true
        });
        await db.SaveChangesAsync(cancellationToken);

        #endregion
    }
}
