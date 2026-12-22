using DevTrack.Database.Entities;
using DevTrack.Domain.Shared.Database;
using DevTrack.Features.TrainingManagement.Calendar;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace DevTrack.Domain.Tests;

[Collection("SQLite")]
public sealed class CalendarActionTests
{
    [Theory]
    [InlineData("Replacement Day", true)]
    [InlineData("Holiday", false)]
    [InlineData("Assignment Day", false)]
    public async Task EditCalendar_DerivesAttendanceAndPreservesDate(string type, bool required)
    {
        await using var db = TestDbContextFactory.Create();
        var date = new DateOnly(2026, 5, 1);
        db.TblBatches.Add(new TblBatches { Id = 1, BatchName = "Calendar", StartDate = date, EndDate = date });
        db.TblTrainingCalendar.Add(new TblTrainingCalendar { Id = 1, BatchId = 1, TrainingDate = date, DayType = "Class Day", IsAttendanceRequired = true });
        await db.SaveChangesAsync();
        var action = new UpdateCalendarDayAction(new DbConnectionFactory(db), NullLogger<UpdateCalendarDayAction>.Instance);
        var result = await action.ExecuteAsync(new CalendarDayRequest
        {
            Id = 1,
            DayType = type,
            AssignmentTitle = "Exercise",
            AssignmentDueDate = date.AddDays(1)
        });
        Assert.True(result.IsSuccess, result.Message);
        var day = await db.TblTrainingCalendar.AsNoTracking().SingleAsync();
        Assert.Equal(required, day.IsAttendanceRequired);
        Assert.Equal(date, day.TrainingDate);
    }

    [Fact]
    public async Task ExistingAttendance_RejectsHolidayAndInvalidAssignmentWithoutChanges()
    {
        await using var db = TestDbContextFactory.Create();
        var date = new DateOnly(2026, 5, 1);
        db.TblBatches.Add(new TblBatches { Id = 1, BatchName = "Calendar", StartDate = date, EndDate = date });
        db.TblDevelopers.Add(new TblDevelopers { Id = 1, FullName = "Developer" });
        db.TblTrainingCalendar.Add(new TblTrainingCalendar { Id = 1, BatchId = 1, TrainingDate = date, DayType = "Class Day", IsAttendanceRequired = true });
        db.TblAttendanceRecords.Add(new TblAttendanceRecords { BatchId = 1, DeveloperId = 1, TrainingDate = date, Status = "Present" });
        await db.SaveChangesAsync();
        var action = new UpdateCalendarDayAction(new DbConnectionFactory(db), NullLogger<UpdateCalendarDayAction>.Instance);
        Assert.True((await action.ExecuteAsync(new CalendarDayRequest { Id = 1, DayType = "Holiday" })).IsFailure);
        Assert.True((await action.ExecuteAsync(new CalendarDayRequest { Id = 1, DayType = "Assignment Day", AssignmentTitle = "Missing due date" })).IsFailure);
        Assert.Equal("Class Day", (await db.TblTrainingCalendar.AsNoTracking().SingleAsync()).DayType);
        Assert.Single(await db.TblAttendanceRecords.ToListAsync());
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => action.ExecuteAsync(new CalendarDayRequest { Id = 1 }, cancellation.Token));
    }
}
