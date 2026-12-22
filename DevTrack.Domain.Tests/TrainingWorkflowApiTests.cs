using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DevTrack.Database.Entities;
using DevTrack.Features.Access.Auth;
using DevTrack.Features.TrainingManagement.Assignments;
using DevTrack.Features.TrainingManagement.Batches;
using DevTrack.Features.TrainingManagement.Calendar;
using DevTrack.Features.TrainingManagement.Developers;
using DevTrack.Features.TrainingManagement.Leaves;
using DevTrack.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DevTrack.Domain.Tests;

[Collection("SQLite")]
public sealed class TrainingWorkflowApiTests
{
    [Fact]
    public async Task StaffRecords_AdminReviews_AndUnauthorizedWritesAreRejected()
    {
        await using var factory = ApiAuthenticationTests.CreateFactory();
        using var admin = factory.CreateClient();
        using var staff = factory.CreateClient();
        await SignInAsync(admin, "admin", "admin@123");
        await SignInAsync(staff, "staff", "staff@123");
        var date = new DateOnly(2027, 5, 1);
        var developerResponse = await admin.PostAsJsonAsync("/api/developers", new DeveloperRequest { FullName = "Workflow developer", IsActive = true });
        var developer = (await developerResponse.Content.ReadFromJsonAsync<Result<DeveloperResponse>>())!.Data!;
        var batchResponse = await admin.PostAsJsonAsync("/api/batches", new BatchRequest
        {
            BatchName = "Workflow batch",
            StartDate = date,
            EndDate = date,
            SelectedDays = [date.DayOfWeek],
            MonthlyLeaveAllowed = 1
        });
        var batch = (await batchResponse.Content.ReadFromJsonAsync<Result<BatchResponse>>())!.Data!;
        var roster = await admin.PostAsJsonAsync($"/api/batches/{batch.Id}/assignments", new[] { developer.Id });
        Assert.True((await roster.Content.ReadFromJsonAsync<Result>())!.IsSuccess);
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DevTrackDbContext>();
        var day = await db.TblTrainingCalendar.SingleAsync(item => item.BatchId == batch.Id);
        var calendar = new CalendarDayRequest { Id = day.Id, DayType = "Class Day", AssignmentTitle = "Exercise", AssignmentDueDate = date };
        Assert.Equal(HttpStatusCode.Forbidden, (await staff.PostAsJsonAsync("/api/calendar/update", calendar)).StatusCode);
        Assert.True((await (await admin.PostAsJsonAsync("/api/calendar/update", calendar)).Content.ReadFromJsonAsync<Result>())!.IsSuccess);
        var submission = new AssignmentRequest { BatchId = batch.Id, DeveloperId = developer.Id, TrainingDate = date, SubmissionText = "Completed work" };
        Assert.True((await (await staff.PostAsJsonAsync("/api/assignments/submit", submission)).Content.ReadFromJsonAsync<Result>())!.IsSuccess);
        var submissionId = await db.TblAssignmentSubmissions.Where(item => item.BatchId == batch.Id).Select(item => item.Id).SingleAsync();
        var review = new AssignmentReviewRequest { Id = submissionId, Score = 90, Feedback = "Reviewed" };
        Assert.Equal(HttpStatusCode.Forbidden, (await staff.PostAsJsonAsync("/api/assignments/review", review)).StatusCode);
        Assert.True((await (await admin.PostAsJsonAsync("/api/assignments/review", review)).Content.ReadFromJsonAsync<Result>())!.IsSuccess);
        var leave = new LeaveRequest { BatchId = batch.Id, DeveloperId = developer.Id, LeaveDate = date, Reason = "Appointment" };
        Assert.True((await (await staff.PostAsJsonAsync("/api/leaves/request", leave)).Content.ReadFromJsonAsync<Result>())!.IsSuccess);
        var leaveId = await db.TblLeaveRecords.Where(item => item.BatchId == batch.Id).Select(item => item.Id).SingleAsync();
        var decision = new LeaveReviewRequest { Id = leaveId, Approve = true };
        Assert.Equal(HttpStatusCode.Forbidden, (await staff.PostAsJsonAsync("/api/leaves/review", decision)).StatusCode);
        Assert.True((await (await admin.PostAsJsonAsync("/api/leaves/review", decision)).Content.ReadFromJsonAsync<Result>())!.IsSuccess);
        Assert.Equal("admin", (await db.TblLeaveRecords.AsNoTracking().SingleAsync(item => item.Id == leaveId)).ApprovedBy);
        Assert.Equal("Approved", (await db.TblLeaveRecords.AsNoTracking().SingleAsync(item => item.Id == leaveId)).Status);
        var assignments = await staff.GetFromJsonAsync<Result<AssignmentPage>>($"/api/assignments?batchId={batch.Id}");
        Assert.Equal(90, Assert.Single(assignments!.Data!.Items).Score);
        Assert.Equal(HttpStatusCode.Unauthorized, (await factory.CreateClient().GetAsync("/api/leaves?batchId=1")).StatusCode);
    }

    private static async Task SignInAsync(HttpClient client, string username, string password)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(username, password));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", (await response.Content.ReadFromJsonAsync<LoginResponse>())!.AccessToken);
    }
}
