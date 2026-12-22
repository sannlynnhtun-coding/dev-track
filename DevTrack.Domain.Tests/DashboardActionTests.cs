using Microsoft.Extensions.Logging.Abstractions;
using DevTrack.Database.Entities;
using DevTrack.Features.TrainingManagement.Dashboard;

namespace DevTrack.Domain.Tests;

[Collection("SQLite")]
public class DashboardActionTests
{
    [Fact]
    public async Task GetDashboardData_ShouldReturnTotalsRatesAndRecentData()
    {
        using var db = TestDbContextFactory.Create();
        var today = DateOnly.FromDateTime(DateTime.Today);

        db.TblBatches.AddRange(
            new TblBatches { Id = 1, BatchName = "Active", MentorName = "M1", StartDate = today.AddDays(-1), EndDate = today.AddDays(10), CreatedAt = DateTime.Today.AddDays(-1) },
            new TblBatches { Id = 2, BatchName = "Past", MentorName = "M2", StartDate = today.AddDays(-30), EndDate = today.AddDays(-10), CreatedAt = DateTime.Today.AddDays(-2) });
        db.TblDevelopers.AddRange(
            new TblDevelopers { Id = 1, FullName = "Dev A", IsActive = true },
            new TblDevelopers { Id = 2, FullName = "Dev B", IsActive = true });
        db.TblBatchDevelopers.Add(new TblBatchDevelopers { BatchId = 1, DeveloperId = 1 });
        db.TblAttendanceRecords.AddRange(
            new TblAttendanceRecords { BatchId = 1, DeveloperId = 1, TrainingDate = today.AddDays(-1), Status = "Present" },
            new TblAttendanceRecords { BatchId = 1, DeveloperId = 1, TrainingDate = today, Status = "Absent" });
        await db.SaveChangesAsync();

        var service = new DashboardActions(db, NullLogger<DashboardActions>.Instance);
        var result = await service.GetDashboardDataAsync();

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal(2, result.Data.TotalBatches);
        Assert.Equal(2, result.Data.TotalDevelopers);
        Assert.Equal(1, result.Data.ActiveBatches);
        Assert.Equal(50m, result.Data.OverallAttendanceRate);
        Assert.NotEmpty(result.Data.RecentBatches);
        Assert.NotEmpty(result.Data.AttendanceTrends);
    }
    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 25)]
    public async Task BatchAverage_UsesAllRequiredRosterSlotsAndMatchesReport(int presentMarks, int expected)
    {
        await using var db = TestDbContextFactory.Create();
        var date = new DateOnly(2026, 5, 1);
        db.TblBatches.Add(new TblBatches { Id = 1, BatchName = "Metric", StartDate = date, EndDate = date.AddDays(1) });
        db.TblDevelopers.AddRange(new TblDevelopers { Id = 1, FullName = "First" }, new TblDevelopers { Id = 2, FullName = "Second" });
        db.TblBatchDevelopers.AddRange(new TblBatchDevelopers { BatchId = 1, DeveloperId = 1 }, new TblBatchDevelopers { BatchId = 1, DeveloperId = 2 });
        for (var offset = 0; offset < 2; offset++)
        {
            db.TblTrainingCalendar.Add(new TblTrainingCalendar
            {
                BatchId = 1, TrainingDate = date.AddDays(offset), DayType = "Class Day", IsAttendanceRequired = true
            });
        }
        db.TblAttendanceRecords.Add(new TblAttendanceRecords
        {
            BatchId = 1, DeveloperId = 1, TrainingDate = date, Status = presentMarks == 1 ? "Present" : "Late"
        });
        await db.SaveChangesAsync();
        var connections = new DevTrack.Domain.Shared.Database.DbConnectionFactory(db);
        var dashboard = await new GetDashboardAction(connections, NullLogger<GetDashboardAction>.Instance).ExecuteAsync();
        var report = await new GetDashboardReportAction(connections, NullLogger<GetDashboardReportAction>.Instance).ExecuteAsync();
        Assert.True(dashboard.IsSuccess);
        Assert.True(report.IsSuccess);
        Assert.Equal(expected, Assert.Single(dashboard.Data!.RecentBatches).AverageAttendance);
        Assert.Equal(expected, Assert.Single(report.Data!).AverageAttendance);
    }
}
