using System.Net;
using System.Text.RegularExpressions;
using DevTrack.Database.Entities;
using DevTrack.WebApp;
using DevTrack.WebApp.Shared.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DevTrack.Domain.Tests;

[Collection("SQLite")]
public sealed class RoadmapWebTests
{
    [Fact]
    public async Task NewScreens_RenderPostThroughApiAndKeepAntiforgeryAndPermissionChecks()
    {
        await using var api = ApiAuthenticationTests.CreateFactory();
        await using var web = new WebApplicationFactory<WebAppAssemblyMarker>().WithWebHostBuilder(builder =>
            builder.ConfigureServices(services => services.AddHttpClient(ApiClientBase.ClientName).ConfigurePrimaryHttpMessageHandler(() => api.Server.CreateHandler())));
        using var admin = web.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        using var staff = web.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        await SignInAsync(admin, "admin", "admin@123");
        await SignInAsync(staff, "staff", "staff@123");
        using var scope = api.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DevTrackDbContext>();
        var day = await db.TblTrainingCalendar.OrderBy(item => item.TrainingDate).FirstAsync(item => item.IsAttendanceRequired == true);
        var developerId = await db.TblBatchDevelopers.Where(item => item.BatchId == day.BatchId).Select(item => item.DeveloperId).FirstAsync();
        var edit = await admin.GetStringAsync($"/Calendar/Edit?id={day.Id}");
        Assert.Contains("Save calendar day", edit);
        Assert.Equal(HttpStatusCode.BadRequest, (await admin.PostAsync("/Calendar/Edit", new FormUrlEncodedContent(new Dictionary<string, string> { ["Id"] = day.Id.ToString() }))).StatusCode);
        var calendar = await admin.PostAsync("/Calendar/Edit", Form(edit, new()
        {
            ["Id"] = day.Id.ToString(),
            ["DayType"] = "Replacement Day",
            ["AssignmentTitle"] = "Calendar exercise",
            ["AssignmentDueDate"] = day.TrainingDate.ToString("yyyy-MM-dd")
        }));
        Assert.Equal(HttpStatusCode.Redirect, calendar.StatusCode);
        var page = await staff.GetStringAsync($"/Assignments?batchId={day.BatchId}");
        Assert.Contains("Calendar exercise", page);
        Assert.DoesNotContain("Save review", page);
        var submit = await staff.PostAsync("/Assignments/Submit", Form(page, new()
        {
            ["BatchId"] = day.BatchId.ToString(),
            ["DeveloperId"] = developerId.ToString(),
            ["TrainingDate"] = day.TrainingDate.ToString("yyyy-MM-dd"),
            ["SubmissionText"] = "<script>untrusted</script>"
        }));
        Assert.Equal(HttpStatusCode.Redirect, submit.StatusCode);
        page = await staff.GetStringAsync($"/Assignments?batchId={day.BatchId}");
        Assert.Contains("&lt;script&gt;untrusted&lt;/script&gt;", page);
        var leavePage = await staff.GetStringAsync($"/Leaves?batchId={day.BatchId}");
        var leave = await staff.PostAsync("/Leaves/Request", Form(leavePage, new()
        {
            ["BatchId"] = day.BatchId.ToString(),
            ["DeveloperId"] = developerId.ToString(),
            ["LeaveDate"] = day.TrainingDate.ToString("yyyy-MM-dd"),
            ["Reason"] = "Appointment"
        }));
        Assert.Equal(HttpStatusCode.Redirect, leave.StatusCode);
        Assert.Contains("Pending", await admin.GetStringAsync($"/Leaves?batchId={day.BatchId}"));
        var denied = await staff.GetAsync("/Administration");
        Assert.Equal(HttpStatusCode.Redirect, denied.StatusCode);
        Assert.Contains("/Account/Denied", denied.Headers.Location!.OriginalString);
        var administration = await admin.GetStringAsync("/Administration");
        Assert.Contains("Create user", administration);
        Assert.Contains("Granted permissions", administration);
        var role = await admin.PostAsync("/Administration/SaveRole", Form(administration, new() { ["Id"] = "0", ["RoleName"] = "UI reader" }));
        Assert.Equal(HttpStatusCode.Redirect, role.StatusCode);
        Assert.Contains("UI reader", await admin.GetStringAsync("/Administration"));
    }

    [Fact]
    public async Task Startup_RejectsOldSchemaWithoutSeedingOrChangingIt()
    {
        await using var db = TestDbContextFactory.Create();
        await db.Database.ExecuteSqlRawAsync("PRAGMA user_version=1;");
        var setup = new DevTrack.Domain.DatabaseSetup(db, Microsoft.Extensions.Logging.Abstractions.NullLogger<DevTrack.Domain.DatabaseSetup>.Instance);
        var failure = await Assert.ThrowsAsync<InvalidOperationException>(() => setup.InitializeAsync());
        Assert.Contains("upgrade", failure.Message);
        Assert.Empty(await db.TblUsers.ToListAsync());
    }

    private static FormUrlEncodedContent Form(string html, Dictionary<string, string> values)
    {
        var match = Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        Assert.True(match.Success);
        values["__RequestVerificationToken"] = WebUtility.HtmlDecode(match.Groups[1].Value);
        return new FormUrlEncodedContent(values);
    }

    private static async Task SignInAsync(HttpClient client, string username, string password)
    {
        var html = await client.GetStringAsync("/Account/Login");
        var response = await client.PostAsync("/Account/Login", Form(html, new() { ["Username"] = username, ["Password"] = password, ["ReturnUrl"] = "/" }));
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }
}
