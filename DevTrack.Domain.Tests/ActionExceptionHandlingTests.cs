using Microsoft.Extensions.Logging.Abstractions;
using DevTrack.Database.Entities;
using DevTrack.Features.TrainingManagement.Batches;
using DevTrack.Features.TrainingManagement.Dashboard;
using DevTrack.Features.TrainingManagement.Developers;
using DevTrack.Features.TrainingManagement.Training;
using DevTrack.Features.Access.Auth;
using DevTrack.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DevTrack.Domain.Tests;

[Collection("SQL Server")]
public class ActionExceptionHandlingTests
{
    [Theory]
    [InlineData("batches")]
    [InlineData("developers")]
    [InlineData("dashboard")]
    [InlineData("training")]
    public async Task ReadAsync_ReturnsSafeFailureWhenDatabaseIsUnavailable(string feature)
    {
        var context = TestDbContextFactory.Create();
        await context.DisposeAsync();

        Result result = feature switch
        {
            "batches" => await new BatchActions(context, NullLogger<BatchActions>.Instance).GetBatchesAsync(new PaginationRequest()),
            "developers" => await new DeveloperActions(context, NullLogger<DeveloperActions>.Instance).GetDeveloperByIdAsync(1),
            "dashboard" => await new DashboardActions(context, NullLogger<DashboardActions>.Instance).GetDashboardDataAsync(),
            _ => await new TrainingActions(context, NullLogger<TrainingActions>.Instance).GetClassDaysAsync(1)
        };

        Assert.True(result.IsFailure);
        Assert.Equal("Unable to complete the operation. Please try again.", result.Message);
    }

    [Fact]
    public async Task CreateDeveloperAsync_LogsDatabaseExceptionAndReturnsSafeFailure()
    {
        var failure = new DbUpdateException("Internal database details");
        using var context = new FailingSaveContext(failure);
        var logger = new RecordingLogger<DeveloperActions>();
        var service = new DeveloperActions(context, logger);

        var result = await service.CreateDeveloperAsync(new DeveloperRequest { FullName = "Developer" });

        Assert.True(result.IsFailure);
        Assert.DoesNotContain("Internal database details", result.Message);
        Assert.Same(failure, logger.Exception);
        Assert.Equal(LogLevel.Error, logger.Level);
        Assert.StartsWith("ExecuteAsync =>", logger.Message);
    }

    [Fact]
    public async Task CreateBatchAsync_ReturnsSafeFailureOnSaveError()
    {
        using var context = new FailingSaveContext(new DbUpdateException("Save failed"));

        var date = new DateOnly(2026, 5, 1);
        var result = await new BatchActions(context, NullLogger<BatchActions>.Instance).CreateBatchAsync(new BatchRequest
        {
            BatchName = "Batch",
            StartDate = date,
            EndDate = date,
            SelectedDays = [date.DayOfWeek]
        });

        Assert.True(result.IsFailure);
        Assert.Empty(context.TblBatches);
        Assert.Empty(context.TblTrainingCalendar);
    }

    [Fact]
    public async Task CreateDeveloperAsync_PropagatesCancellationWithoutLoggingError()
    {
        var cancellation = new OperationCanceledException();
        using var context = new FailingSaveContext(cancellation);
        var logger = new RecordingLogger<DeveloperActions>();
        var service = new DeveloperActions(context, logger);

        var thrown = await Assert.ThrowsAsync<OperationCanceledException>(
            () => service.CreateDeveloperAsync(new DeveloperRequest { FullName = "Developer" }));

        Assert.Same(cancellation, thrown);
        Assert.Null(logger.Exception);
    }

    [Fact]
    public async Task LoginAsync_LogsAndRethrowsDatabaseFailure()
    {
        var context = TestDbContextFactory.Create();
        await context.DisposeAsync();
        var logger = new RecordingLogger<AuthActions>();

        var thrown = await Assert.ThrowsAsync<ObjectDisposedException>(
            () => new AuthActions(context, logger).LoginAsync("admin", "password"));

        Assert.Same(thrown, logger.Exception);
        Assert.StartsWith("ExecuteAsync =>", logger.Message);
        Assert.DoesNotContain("password", logger.Message);
    }

    private sealed class FailingSaveContext(Exception failure) : DevTrackDbContext(
        new DbContextOptionsBuilder<DevTrackDbContext>()
            .UseSqlServer(TestDbContextFactory.CreateDatabase()).Options)
    {
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await Task.FromException<int>(failure);
        }


    }

    private sealed class RecordingLogger<T> : ILogger<T>
    {
        public Exception? Exception { get; private set; }
        public string Message { get; private set; } = string.Empty;
        public LogLevel Level { get; private set; }

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state,
            Exception? exception, Func<TState, Exception?, string> formatter)
        {
            Exception = exception;
            Level = logLevel;
            Message = formatter(state, exception);
        }
    }
}
