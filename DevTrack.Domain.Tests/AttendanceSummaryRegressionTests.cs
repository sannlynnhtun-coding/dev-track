using Microsoft.Extensions.Logging.Abstractions;
using DevTrack.Database.Entities;
using DevTrack.Features.TrainingManagement.Developers;
using DevTrack.Features.TrainingManagement.Training;
using DevTrack.Shared;

namespace DevTrack.Domain.Tests;

[Collection("SQL Server")]
public class AttendanceSummaryRegressionTests
{
    [Theory]
    [InlineData(10, 8, 80, "Eligible", null)]
    [InlineData(10, 8, 80, "Warning", 85)]
    [InlineData(10, 7, 70, "Warning", null)]
    [InlineData(10, 6, 60, "Not Eligible", null)]
    [InlineData(0, 0, 0, "Not Eligible", null)]
    [InlineData(3, 2, 66.67, "Not Eligible", null)]
    public async Task SummariesAsync_PreserveThresholdsAndCounts(
        int totalClasses, int presentDays, double expectedPercent, string expectedStatus, int? minAttendancePercent)
    {
        using var db = TestDbContextFactory.Create();
        var startDate = new DateOnly(2026, 5, 1);
        db.TblBatches.Add(new TblBatches { Id = 1, BatchName = "Batch", StartDate = startDate, MinAttendancePercent = minAttendancePercent });
        db.TblDevelopers.AddRange(
            new TblDevelopers { Id = 1, FullName = "Alpha" },
            new TblDevelopers { Id = 2, FullName = "Beta" });
        db.TblBatchDevelopers.AddRange(
            new TblBatchDevelopers { BatchId = 1, DeveloperId = 1 },
            new TblBatchDevelopers { BatchId = 1, DeveloperId = 2 });

        for (var day = 0; day < totalClasses; day++)
        {
            db.TblTrainingCalendar.Add(new TblTrainingCalendar
            {
                BatchId = 1, TrainingDate = startDate.AddDays(day),
                DayType = "Class Day", IsAttendanceRequired = true
            });
        }

        var statuses = Enumerable.Repeat("Present", presentDays)
            .Concat(["Absent", "Leave", "Late"]).ToArray();
        for (var day = 0; day < statuses.Length; day++)
        {
            db.TblAttendanceRecords.Add(new TblAttendanceRecords
            {
                BatchId = 1, DeveloperId = 1,
                TrainingDate = startDate.AddDays(day), Status = statuses[day]
            });
        }

        await db.SaveChangesAsync();
        var trainingService = new TrainingActions(db, NullLogger<TrainingActions>.Instance);
        var paged = await trainingService.GetAttendanceSummaryAsync(1, new PaginationRequest());
        var full = await trainingService.GetFullAttendanceSummaryAsync(1);
        var detail = await new DeveloperActions(db, NullLogger<DeveloperActions>.Instance).GetDeveloperByIdAsync(1);

        Assert.NotNull(full.Data);
        Assert.NotNull(detail.Data?.Attendance);
        var summary = Assert.Single(paged.Data, item => item.DeveloperId == 1);
        var fullSummary = Assert.Single(full.Data, item => item.DeveloperId == 1);
        Assert.Equal(presentDays, summary.PresentDays);
        Assert.Equal(1, summary.AbsentDays);
        Assert.Equal(1, summary.LeaveDays);
        Assert.Equal((decimal)expectedPercent, summary.AttendancePercent);
        Assert.Equal(expectedStatus, summary.Status);
        Assert.Equal(summary.AttendancePercent, fullSummary.AttendancePercent);
        Assert.Equal(summary.Status, fullSummary.Status);
        Assert.Equal(summary.AttendancePercent, detail.Data.Attendance.AttendancePercent);
        Assert.Equal(summary.Status, detail.Data.Attendance.Status);
        Assert.Equal(1, detail.Data.Attendance.LateDays);
        var otherDeveloper = Assert.Single(full.Data, item => item.DeveloperId == 2);
        Assert.Equal(0, otherDeveloper.PresentDays);
        Assert.Equal(0, otherDeveloper.AttendancePercent);
    }
}
