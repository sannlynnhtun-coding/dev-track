using DevTrack.Database.Entities;
using DevTrack.Domain.Shared.Database;
using DevTrack.Features.TrainingManagement.Batches;
using DevTrack.Features.TrainingManagement.Training;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace DevTrack.Domain.Tests;

[Collection("SQLite")]
public class SqliteActionTests
{
    [Fact]
    public async Task CreateBatch_UsesProductionIdentityColumnsAndCommitsCalendar()
    {
        var options = new DbContextOptionsBuilder<DevTrackDbContext>()
            .UseSqlite(TestDbContextFactory.CreateDatabase()).Options;
        await using var db = new DevTrackDbContext(options);
        var action = new CreateBatchAction(db, NullLogger<CreateBatchAction>.Instance);
        var date = new DateOnly(2026, 5, 1);

        var result = await action.ExecuteAsync(new BatchRequest
        {
            BatchName = "Identity test", StartDate = date, EndDate = date.AddDays(1),
            SelectedDays = [date.DayOfWeek]
        });

        Assert.True(result.IsSuccess, result.Message);
        Assert.True(result.Data!.Id > 0);
        Assert.Equal(2, await db.TblTrainingCalendar.CountAsync());
        Assert.Equal(1, await db.TblTrainingCalendar.CountAsync(day => day.IsAttendanceRequired == true));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task CalendarSaveFailure_RollsBackBatchAndCalendar(bool isCancellation)
    {
        var connectionString = TestDbContextFactory.CreateDatabase();
        var options = new DbContextOptionsBuilder<DevTrackDbContext>().UseSqlite(connectionString).Options;
        var failure = isCancellation
            ? (Exception)new OperationCanceledException()
            : new DbUpdateException("Calendar save failed");
        await using var db = new CalendarFailureContext(options, failure);
        var action = new CreateBatchAction(db, NullLogger<CreateBatchAction>.Instance);
        var date = new DateOnly(2026, 5, 1);
        var request = new BatchRequest
        {
            BatchName = "Rollback test", StartDate = date, EndDate = date.AddDays(1),
            SelectedDays = [date.DayOfWeek]
        };

        if (isCancellation)
        {
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => action.ExecuteAsync(request));
        }
        else
        {
            Assert.True((await action.ExecuteAsync(request)).IsFailure);
        }

        await using var verification = new DevTrackDbContext(options);
        Assert.Empty(await verification.TblBatches.ToListAsync());
        Assert.Empty(await verification.TblTrainingCalendar.ToListAsync());
    }

    [Fact]
    public async Task ConcurrentAttendance_LeavesExactlyOneMarkPerDeveloper()
    {
        await using var db = TestDbContextFactory.Create();
        var date = new DateOnly(2026, 5, 1);
        db.TblBatches.Add(new TblBatches { Id = 1, BatchName = "Concurrency", StartDate = date, EndDate = date });
        db.TblDevelopers.Add(new TblDevelopers { Id = 1, FullName = "Developer" });
        db.TblBatchDevelopers.Add(new TblBatchDevelopers { BatchId = 1, DeveloperId = 1 });
        db.TblTrainingCalendar.Add(new TblTrainingCalendar
        {
            BatchId = 1, TrainingDate = date, DayType = "Class Day", IsAttendanceRequired = true
        });
        var createdAt = new DateTime(2026, 4, 30, 10, 0, 0);
        db.TblAttendanceRecords.Add(new TblAttendanceRecords
        {
            Id = 1, BatchId = 1, DeveloperId = 1, TrainingDate = date, Status = "Absent", CreatedAt = createdAt
        });
        await db.SaveChangesAsync();

        var action = new MarkAttendanceAction(new DbConnectionFactory(db), NullLogger<MarkAttendanceAction>.Instance);
        BulkAttendanceRequest Request(string status) => new()
        {
            BatchId = 1, TrainingDate = date,
            Markings = [new AttendanceMarkingModel { DeveloperId = 1, Status = status }]
        };

        var results = await Task.WhenAll(action.ExecuteAsync(Request("Present")), action.ExecuteAsync(Request("Late")));

        Assert.All(results, result => Assert.True(result.IsSuccess, result.Message));
        var record = Assert.Single(await db.TblAttendanceRecords.AsNoTracking().ToListAsync());
        Assert.Equal(1, record.Id);
        Assert.Equal(createdAt, record.CreatedAt);
    }

    [Fact]
    public async Task AssignmentFailure_RollsBackPreviousRoster()
    {
        await using var db = TestDbContextFactory.Create();
        var date = new DateOnly(2026, 5, 1);
        db.TblBatches.Add(new TblBatches { Id = 1, BatchName = "Rollback", StartDate = date, EndDate = date });
        db.TblDevelopers.Add(new TblDevelopers { Id = 1, FullName = "Developer" });
        db.TblBatchDevelopers.Add(new TblBatchDevelopers { BatchId = 1, DeveloperId = 1 });
        await db.SaveChangesAsync();
        var action = new UpdateAssignmentsAction(new DbConnectionFactory(db), NullLogger<UpdateAssignmentsAction>.Instance);

        var result = await action.ExecuteAsync(1, [999]);

        Assert.True(result.IsFailure);
        Assert.Equal(1, (await db.TblBatchDevelopers.AsNoTracking().SingleAsync()).DeveloperId);
    }

    [Fact]
    public async Task Summary_UsesExistingMidpointRoundingAndUnroundedEligibility()
    {
        await using var db = TestDbContextFactory.Create();
        var date = new DateOnly(2026, 5, 1);
        db.TblBatches.Add(new TblBatches { Id = 1, BatchName = "Rounding", StartDate = date, EndDate = date.AddDays(31) });
        db.TblDevelopers.Add(new TblDevelopers { Id = 1, FullName = "Developer" });
        db.TblBatchDevelopers.Add(new TblBatchDevelopers { BatchId = 1, DeveloperId = 1 });
        for (var offset = 0; offset < 32; offset++)
        {
            db.TblTrainingCalendar.Add(new TblTrainingCalendar
            {
                BatchId = 1, TrainingDate = date.AddDays(offset), DayType = "Class Day", IsAttendanceRequired = true
            });
        }
        db.TblAttendanceRecords.Add(new TblAttendanceRecords { BatchId = 1, DeveloperId = 1, TrainingDate = date, Status = "Present" });
        await db.SaveChangesAsync();

        var action = new GetFullAttendanceSummaryAction(new DbConnectionFactory(db), NullLogger<GetFullAttendanceSummaryAction>.Instance);
        var result = await action.ExecuteAsync(1);

        Assert.True(result.IsSuccess, result.Message);
        Assert.Equal(3.12m, Assert.Single(result.Data!).AttendancePercent);
    }
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task WriteFailure_RollsBackEarlierChanges(bool isAttendance)
    {
        await using var db = TestDbContextFactory.Create();
        var date = new DateOnly(2026, 5, 1);
        db.TblBatches.Add(new TblBatches { Id = 1, BatchName = "Atomic write", StartDate = date, EndDate = date });
        db.TblDevelopers.AddRange(
            new TblDevelopers { Id = 1, FullName = "First" },
            new TblDevelopers { Id = 2, FullName = "Second" });
        db.TblBatchDevelopers.Add(new TblBatchDevelopers { BatchId = 1, DeveloperId = 1 });
        if (isAttendance)
        {
            db.TblBatchDevelopers.Add(new TblBatchDevelopers { BatchId = 1, DeveloperId = 2 });
            db.TblTrainingCalendar.Add(new TblTrainingCalendar
            {
                BatchId = 1, TrainingDate = date, DayType = "Class Day", IsAttendanceRequired = true
            });
            db.TblAttendanceRecords.Add(new TblAttendanceRecords
            {
                BatchId = 1, DeveloperId = 1, TrainingDate = date, Status = "Absent"
            });
        }
        await db.SaveChangesAsync();

        var trigger = isAttendance
            ? "CREATE TRIGGER RejectWrite BEFORE INSERT ON TblAttendanceRecords WHEN NEW.DeveloperId = 2 BEGIN SELECT RAISE(ABORT, 'Write rejected'); END;"
            : "CREATE TRIGGER RejectWrite BEFORE INSERT ON TblBatchDevelopers WHEN NEW.DeveloperId = 2 BEGIN SELECT RAISE(ABORT, 'Write rejected'); END;";
        await db.Database.ExecuteSqlRawAsync(trigger);
        var connections = new DbConnectionFactory(db);
        if (isAttendance)
        {
            var action = new MarkAttendanceAction(connections, NullLogger<MarkAttendanceAction>.Instance);
            var result = await action.ExecuteAsync(new BulkAttendanceRequest
            {
                BatchId = 1, TrainingDate = date,
                Markings = [
                    new AttendanceMarkingModel { DeveloperId = 1, Status = "Present" },
                    new AttendanceMarkingModel { DeveloperId = 2, Status = "Late" }
                ]
            });
            Assert.True(result.IsFailure);
            var record = Assert.Single(await db.TblAttendanceRecords.AsNoTracking().ToListAsync());
            Assert.Equal("Absent", record.Status);
        }
        else
        {
            var action = new UpdateAssignmentsAction(connections, NullLogger<UpdateAssignmentsAction>.Instance);
            Assert.True((await action.ExecuteAsync(1, [2])).IsFailure);
            Assert.Equal(1, (await db.TblBatchDevelopers.AsNoTracking().SingleAsync()).DeveloperId);
        }
    }

    private sealed class CalendarFailureContext(DbContextOptions<DevTrackDbContext> options, Exception failure)
        : DevTrackDbContext(options)
    {
        private int saveCount;

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            saveCount++;
            if (saveCount == 2)
            {
                throw failure;
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
