using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DevTrack.Database.Entities;
using DevTrack.Features.Access.Auth;
using DevTrack.Features.TrainingManagement.Administration;
using DevTrack.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DevTrack.Domain.Tests;

[Collection("SQLite")]
public sealed class AdministrationApiTests
{
    [Fact]
    public async Task ManageUsersAndRoles_ProtectsLastAdministratorAndNeverReturnsSecrets()
    {
        await using var factory = ApiAuthenticationTests.CreateFactory();
        using var client = factory.CreateClient();
        await SignInAsync(client, "admin", "admin@123");
        using var staff = factory.CreateClient();
        await SignInAsync(staff, "staff", "staff@123");
        Assert.Equal(HttpStatusCode.Forbidden, (await staff.GetAsync("/api/administration")).StatusCode);
        var page = await client.GetFromJsonAsync<Result<AdministrationPage>>("/api/administration");
        Assert.True(page!.IsSuccess);
        var admin = page.Data!.Users.Single(user => user.Username == "admin");
        var request = new SaveUserRequest
        {
            Id = admin.Id,
            Username = admin.Username,
            DisplayName = admin.DisplayName,
            RoleId = admin.RoleId,
            IsActive = false
        };
        var blocked = await client.PostAsJsonAsync("/api/administration/users", request);
        Assert.True((await blocked.Content.ReadFromJsonAsync<Result>())!.IsFailure);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/me")).StatusCode);
        var stripped = new SaveRoleRequest { Id = admin.RoleId, RoleName = "Admin", PermissionIds = [] };
        Assert.True((await (await client.PostAsJsonAsync("/api/administration/roles", stripped)).Content.ReadFromJsonAsync<Result>())!.IsFailure);
        var grant = page.Data.Permissions.Single(permission => permission.PermissionName == "batches.read");
        var role = new SaveRoleRequest { RoleName = "Batch reader", PermissionIds = [grant.Id] };
        Assert.True((await (await client.PostAsJsonAsync("/api/administration/roles", role)).Content.ReadFromJsonAsync<Result>())!.IsSuccess);
        page = await client.GetFromJsonAsync<Result<AdministrationPage>>("/api/administration");
        var roleId = page!.Data!.Roles.Single(item => item.RoleName == "Batch reader").Id;
        var create = new SaveUserRequest { Username = "new-reader", DisplayName = "New reader", RoleId = roleId, Password = "reader-password", IsActive = true };
        Assert.True((await (await client.PostAsJsonAsync("/api/administration/users", create)).Content.ReadFromJsonAsync<Result>())!.IsSuccess);
        using var reader = factory.CreateClient();
        await SignInAsync(reader, "new-reader", "reader-password");
        Assert.Equal(HttpStatusCode.OK, (await reader.GetAsync("/api/batches")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await reader.GetAsync("/api/developers")).StatusCode);
        role.Id = roleId;
        role.PermissionIds = [];
        Assert.True((await (await client.PostAsJsonAsync("/api/administration/roles", role)).Content.ReadFromJsonAsync<Result>())!.IsSuccess);
        Assert.Equal(HttpStatusCode.Forbidden, (await reader.GetAsync("/api/batches")).StatusCode);
        var json = await client.GetStringAsync("/api/administration");
        Assert.DoesNotContain("password", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("tokenHash", json, StringComparison.OrdinalIgnoreCase);
        page = await client.GetFromJsonAsync<Result<AdministrationPage>>("/api/administration");
        var user = page!.Data!.Users.Single(item => item.Username == "new-reader");
        create.Id = user.Id;
        create.Password = "changed-password";
        Assert.True((await (await client.PostAsJsonAsync("/api/administration/users", create)).Content.ReadFromJsonAsync<Result>())!.IsSuccess);
        Assert.Equal(HttpStatusCode.Unauthorized, (await reader.GetAsync("/me")).StatusCode);
        using var oldLogin = factory.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await oldLogin.PostAsJsonAsync("/api/auth/login", new LoginRequest("new-reader", "reader-password"))).StatusCode);
        await SignInAsync(reader, "new-reader", "changed-password");
        create.IsActive = false;
        create.Password = null;
        Assert.True((await (await client.PostAsJsonAsync("/api/administration/users", create)).Content.ReadFromJsonAsync<Result>())!.IsSuccess);
        Assert.Equal(HttpStatusCode.Unauthorized, (await reader.GetAsync("/me")).StatusCode);
    }

    [Fact]
    public async Task Readiness_ReturnsSafeUnavailableForWrongSchemaWhileLivenessStaysHealthy()
    {
        await using var factory = ApiAuthenticationTests.CreateFactory();
        using var client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/ready")).StatusCode);
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DevTrackDbContext>();
        await db.Database.ExecuteSqlRawAsync("PRAGMA user_version=999;");
        var response = await client.GetAsync("/ready");
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("{\"status\":\"not ready\"}", await response.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health")).StatusCode);
    }

    [Fact]
    public async Task Readiness_MissingDatabaseDoesNotCreateAnEmptyRuntimeFile()
    {
        var path=Path.Combine(Path.GetTempPath(),$"devtrack-missing-{Guid.NewGuid():N}.db");
        var options=new DbContextOptionsBuilder<DevTrackDbContext>().UseSqlite($"Data Source={path}").Options;
        await using var db=new DevTrackDbContext(options);
        var action=new DevTrack.Features.Health.CheckReadinessAction(new DevTrack.Domain.Shared.Database.DbConnectionFactory(db),
            Microsoft.Extensions.Logging.Abstractions.NullLogger<DevTrack.Features.Health.CheckReadinessAction>.Instance);
        Assert.True((await action.ExecuteAsync()).IsFailure);
        Assert.False(File.Exists(path));
    }

    private static async Task SignInAsync(HttpClient client, string username, string password)
    {
        client.DefaultRequestHeaders.Authorization = null;
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(username, password));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", (await response.Content.ReadFromJsonAsync<LoginResponse>())!.AccessToken);
    }
}
