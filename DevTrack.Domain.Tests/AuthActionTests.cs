using Microsoft.Extensions.Logging.Abstractions;
using DevTrack.Domain;
using DevTrack.Database.Entities;
using DevTrack.Features.Access.Auth;
using DevTrack.Shared.Security;

namespace DevTrack.Domain.Tests;

[Collection("SQLite")]
public class AuthActionTests
{
    [Fact]
    public async Task InitializeAsync_PreservesAdminLoginAndDoesNotDuplicateRecords()
    {
        using var db = TestDbContextFactory.Create();
        var service = new AuthActions(db, NullLogger<AuthActions>.Instance);
        var setup = new DatabaseSetup(db, NullLogger<DatabaseSetup>.Instance);
        await setup.InitializeAsync();
        await setup.InitializeAsync();

        var user = await service.LoginAsync("admin", "admin@123");
        Assert.NotNull(user);
        Assert.NotNull(await service.LoginAsync("ADMIN", "admin@123"));
        Assert.Equal(2, db.TblUsers.Count());
        Assert.Equal(2, db.TblRoles.Count());
        Assert.Equal(Permissions.All.Length, db.TblPermissions.Count());
        Assert.Equal(Permissions.All.Length + 4, db.TblRolePermissions.Count());
        var permissions = await service.GetPermissionsAsync(user.Id);
        Assert.Equal(Permissions.All.Order(), permissions.Order());
        Assert.True(await service.HasPermissionAsync(user.Id, Permissions.All[0]));
        Assert.False(await service.HasPermissionAsync(user.Id, "unknown"));
        Assert.Null(await service.LoginAsync("admin", "wrong-password"));

        user.IsActive = false;
        await db.SaveChangesAsync();
        Assert.Null(await service.LoginAsync("admin", "admin@123"));
        Assert.Empty(await service.GetPermissionsAsync(user.Id));
    }

    [Fact]
    public async Task GetMeAsync_ReturnsFailureForMissingUser()
    {
        await using var db = TestDbContextFactory.Create();
        var service = new AuthActions(db, NullLogger<AuthActions>.Instance);

        Assert.True((await service.GetMeAsync(1)).IsFailure);
    }

    [Fact]
    public async Task GetMeAsync_PropagatesCancellationAndStoreFailure()
    {
        var db = TestDbContextFactory.Create();
        var service = new AuthActions(db, NullLogger<AuthActions>.Instance);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => service.GetMeAsync(1, cancellation.Token));
        await db.DisposeAsync();
        await Assert.ThrowsAsync<ObjectDisposedException>(() => service.GetMeAsync(1));
    }

    [Theory]
    [InlineData("malformed")]
    [InlineData("not-base64:not-base64")]
    public async Task LoginAsync_RejectsMalformedStoredHashes(string storedHash)
    {
        using var db = TestDbContextFactory.Create();
        db.TblRoles.Add(new TblRoles { Id = 1, RoleName = "Admin" });
        db.TblUsers.Add(new TblUsers { DisplayName = "Test user", IsActive = true,
            Username = "admin",
            PasswordHash = storedHash,
            RoleId = 1
        });
        await db.SaveChangesAsync();

        Assert.Null(await new AuthActions(db, NullLogger<AuthActions>.Instance).LoginAsync("admin", "test-password"));
    }
}
