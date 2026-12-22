using DevTrack.Database.Entities;
using DevTrack.Domain.Shared.Database;
using DevTrack.Features.TrainingManagement.Assignments;
using DevTrack.Features.TrainingManagement.Leaves;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace DevTrack.Domain.Tests;

[Collection("SQLite")]
public sealed class TrainingRequestTests
{
    private static readonly DateOnly classDate = new(2026, 5, 1);

    [Fact]
    public async Task Submission_RequiresAssignedClassAndPreservesReviewedWork()
    {
        await using var db = TestDbContextFactory.Create();
        await SeedAsync(db);
        var connections = new DbConnectionFactory(db);
        var submit = new SubmitAssignmentAction(connections, NullLogger<SubmitAssignmentAction>.Instance);
        var review = new ReviewAssignmentAction(connections, NullLogger<ReviewAssignmentAction>.Instance);
        var request = new AssignmentRequest { BatchId = 1, DeveloperId = 1, TrainingDate = classDate, SubmissionText = "Work reference" };
        Assert.True((await submit.ExecuteAsync(request)).IsSuccess);
        var id = (await db.TblAssignmentSubmissions.AsNoTracking().SingleAsync()).Id;
        Assert.True((await review.ExecuteAsync(new AssignmentReviewRequest { Id = id, Score = 101 })).IsFailure);
        Assert.True((await review.ExecuteAsync(new AssignmentReviewRequest { Id = id, Score = 90, Feedback = "Reviewed" })).IsSuccess);
        request.SubmissionText = "Replacement";
        Assert.True((await submit.ExecuteAsync(request)).IsFailure);
        request.DeveloperId = 999;
        Assert.True((await submit.ExecuteAsync(request)).IsFailure);
        request.DeveloperId = 1;
        request.TrainingDate = classDate.AddDays(3);
        Assert.True((await submit.ExecuteAsync(request)).IsFailure);
        var stored = await db.TblAssignmentSubmissions.AsNoTracking().SingleAsync();
        Assert.Equal("Work reference", stored.SubmissionText);
        Assert.Equal(90, stored.Score);
    }

    [Fact]
    public async Task Leave_RejectsDuplicatesAndNonClassDatesAndDoesNotRewriteAttendance()
    {
        await using var db = TestDbContextFactory.Create();
        await SeedAsync(db);
        var connections = new DbConnectionFactory(db);
        var request = new RequestLeaveAction(connections, NullLogger<RequestLeaveAction>.Instance);
        var review = new ReviewLeaveAction(connections, NullLogger<ReviewLeaveAction>.Instance);
        var input = new LeaveRequest { BatchId = 1, DeveloperId = 1, LeaveDate = classDate, Reason = "Appointment" };
        Assert.True((await request.ExecuteAsync(input)).IsSuccess);
        Assert.True((await request.ExecuteAsync(input)).IsFailure);
        input.LeaveDate = classDate.AddDays(3);
        Assert.True((await request.ExecuteAsync(input)).IsFailure);
        var id = (await db.TblLeaveRecords.AsNoTracking().SingleAsync()).Id;
        Assert.True((await review.ExecuteAsync(new LeaveReviewRequest { Id = id, Approve = true }, 999)).IsFailure);
        Assert.True((await review.ExecuteAsync(new LeaveReviewRequest { Id = id, Approve = false }, 1)).IsSuccess);
        Assert.True((await review.ExecuteAsync(new LeaveReviewRequest { Id = id, Approve = true }, 1)).IsFailure);
        Assert.Equal("Rejected", (await db.TblLeaveRecords.AsNoTracking().SingleAsync()).Status);
        Assert.Empty(await db.TblAttendanceRecords.ToListAsync());
    }

    [Fact]
    public async Task ConcurrentApprovals_CannotExceedTheMonthlyLimit()
    {
        await using var db = TestDbContextFactory.Create();
        await SeedAsync(db);
        var request = new RequestLeaveAction(new DbConnectionFactory(db), NullLogger<RequestLeaveAction>.Instance);
        for (var offset = 0; offset < 2; offset++)
        {
            Assert.True((await request.ExecuteAsync(new LeaveRequest
            {
                BatchId = 1,
                DeveloperId = 1,
                LeaveDate = classDate.AddDays(offset),
                Reason = "Appointment"
            })).IsSuccess);
        }
        var ids = await db.TblLeaveRecords.Select(leave => leave.Id).ToListAsync();
        var options = new DbContextOptionsBuilder<DevTrackDbContext>().UseSqlite(db.Database.GetConnectionString()).Options;
        var tasks = ids.Select(id => Task.Run(async () =>
        {
            await using var separate = new DevTrackDbContext(options);
            var review = new ReviewLeaveAction(new DbConnectionFactory(separate), NullLogger<ReviewLeaveAction>.Instance);
            return await review.ExecuteAsync(new LeaveReviewRequest { Id = id, Approve = true }, 1);
        }));
        var results = await Task.WhenAll(tasks);
        Assert.Single(results, result => result.IsSuccess);
        Assert.Equal(1, await db.TblLeaveRecords.CountAsync(leave => leave.Status == "Approved"));
        Assert.Equal(1, await db.TblLeaveRecords.CountAsync(leave => leave.Status == "Pending"));
    }

    private static async Task SeedAsync(DevTrackDbContext db)
    {
        db.TblRoles.Add(new TblRoles { Id = 1, RoleName = "Reviewer" });
        db.TblPermissions.Add(new TblPermissions { Id = 1, PermissionName = "leaves.review" });
        db.TblRolePermissions.Add(new TblRolePermissions { RoleId = 1, PermissionId = 1 });
        db.TblUsers.Add(new TblUsers { Id = 1, Username = "reviewer", DisplayName = "Reviewer", RoleId = 1, PasswordHash = "unused", IsActive = true });
        db.TblBatches.Add(new TblBatches { Id = 1, BatchName = "Requests", StartDate = classDate, EndDate = classDate.AddMonths(1), MonthlyLeaveAllowed = 1 });
        db.TblDevelopers.Add(new TblDevelopers { Id = 1, FullName = "Developer" });
        db.TblBatchDevelopers.Add(new TblBatchDevelopers { BatchId = 1, DeveloperId = 1 });
        for (var offset = 0; offset < 2; offset++)
        {
            db.TblTrainingCalendar.Add(new TblTrainingCalendar
            {
                BatchId = 1,
                TrainingDate = classDate.AddDays(offset),
                DayType = "Class Day",
                IsAttendanceRequired = true,
                AssignmentTitle = "Exercise",
                AssignmentDueDate = classDate.AddDays(2)
            });
        }
        await db.SaveChangesAsync();
    }
}
