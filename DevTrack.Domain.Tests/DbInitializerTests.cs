using DevTrack.Database.Entities;

namespace DevTrack.Domain.Tests;

[Collection("SQL Server")]
public class DbInitializerTests
{
    [Fact]
    public async Task InitializeAsync_SeedsRelatedRecordsOnlyOnce()
    {
        using var context = TestDbContextFactory.Create();

        await DbInitializer.InitializeAsync(context);
        await DbInitializer.InitializeAsync(context);

        Assert.Equal(8, context.TblDevelopers.Count());
        Assert.Equal(2, context.TblBatches.Count());
        Assert.Equal(8, context.TblBatchDevelopers.Count());
        Assert.Equal(11, context.TblTrainingCalendar.Count());
        Assert.Equal(12, context.TblAttendanceRecords.Count());
        Assert.Equal(2, context.TblLeaveRecords.Count());
        Assert.Equal(3, context.TblAssignmentSubmissions.Count());
        var developerIds = context.TblDevelopers.Select(developer => developer.Id).ToHashSet();
        var batchIds = context.TblBatches.Select(batch => batch.Id).ToHashSet();
        Assert.All(context.TblBatchDevelopers, assignment =>
        {
            Assert.Contains(assignment.DeveloperId, developerIds);
            Assert.Contains(assignment.BatchId, batchIds);
        });
    }

    [Fact]
    public async Task InitializeAsync_PreservesExistingData()
    {
        using var context = TestDbContextFactory.Create();
        context.TblDevelopers.Add(new TblDevelopers { FullName = "Existing developer" });
        await context.SaveChangesAsync();

        await DbInitializer.InitializeAsync(context);

        Assert.Equal("Existing developer", Assert.Single(context.TblDevelopers).FullName);
        Assert.Empty(context.TblBatches);
        Assert.Empty(context.TblAttendanceRecords);
    }
}
