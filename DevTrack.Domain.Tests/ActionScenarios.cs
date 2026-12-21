using DevTrack.Domain.Shared.Auth;
// Scenario adapters keep existing multi-action regression fixtures focused on their assertions.
using DevTrack.Database.Entities;
using DevTrack.Domain.Shared.Database;
using DevTrack.Features.Access.Auth;
using DevTrack.Features.TrainingManagement.Batches;
using DevTrack.Features.TrainingManagement.Developers;
using DevTrack.Features.TrainingManagement.Training;
using DevTrack.Features.TrainingManagement.Dashboard;
using DevTrack.Shared;
using DevTrack.Shared.Security;
using DevTrack.WebApp.Features.Batches;
using DevTrack.WebApp.Features.Developers;
using DevTrack.WebApp.Features.Training;
using DevTrack.WebApp.Features.Dashboard;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace DevTrack.Domain.Tests;

internal sealed class BatchActions(DevTrackDbContext db, ILogger<BatchActions> logger) : IBatchApiClient
{
    public async Task<PagedResult<BatchResponse>> GetBatchesAsync(PaginationRequest request, CancellationToken cancellationToken = default)
    {
        return await new GetBatchesAction(new DbConnectionFactory(db), new ActionLogger<BatchActions, GetBatchesAction>(logger)).ExecuteAsync(request, cancellationToken);
    }

    public async Task<Result<BatchResponse>> GetBatchByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await new GetBatchAction(db, new ActionLogger<BatchActions, GetBatchAction>(logger)).ExecuteAsync(id, cancellationToken);
    }

    public async Task<Result<BatchResponse>> CreateBatchAsync(BatchRequest request, CancellationToken cancellationToken = default)
    {
        return await new CreateBatchAction(db, new ActionLogger<BatchActions, CreateBatchAction>(logger)).ExecuteAsync(request, cancellationToken);
    }

    public async Task<Result<List<BatchAssignmentModel>>> GetBatchDevelopersAsync(int batchId, CancellationToken cancellationToken = default)
    {
        return await new GetBatchDevelopersAction(new DbConnectionFactory(db), new ActionLogger<BatchActions, GetBatchDevelopersAction>(logger)).ExecuteAsync(batchId, cancellationToken);
    }

    public async Task<Result> UpdateBatchAssignmentsAsync(int batchId, List<int> selectedDeveloperIds, CancellationToken cancellationToken = default)
    {
        return await new UpdateAssignmentsAction(new DbConnectionFactory(db), new ActionLogger<BatchActions, UpdateAssignmentsAction>(logger)).ExecuteAsync(batchId, selectedDeveloperIds, cancellationToken);
    }

}

internal sealed class DeveloperActions(DevTrackDbContext db, ILogger<DeveloperActions> logger) : IDeveloperApiClient
{
    public async Task<PagedResult<DeveloperResponse>> GetDevelopersAsync(PaginationRequest request, CancellationToken cancellationToken = default)
    {
        return await new GetDevelopersAction(new DbConnectionFactory(db), new ActionLogger<DeveloperActions, GetDevelopersAction>(logger)).ExecuteAsync(request, cancellationToken);
    }

    public async Task<Result<DeveloperDetailResponse>> GetDeveloperByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await new GetDeveloperAction(new DbConnectionFactory(db), new ActionLogger<DeveloperActions, GetDeveloperAction>(logger)).ExecuteAsync(id, cancellationToken);
    }

    public async Task<Result<DeveloperResponse>> CreateDeveloperAsync(DeveloperRequest request, CancellationToken cancellationToken = default)
    {
        return await new CreateDeveloperAction(db, new ActionLogger<DeveloperActions, CreateDeveloperAction>(logger)).ExecuteAsync(request, cancellationToken);
    }

}

internal sealed class TrainingActions(DevTrackDbContext db, ILogger<TrainingActions> logger) : ITrainingApiClient
{
    public async Task<Result<List<DateOnly>>> GetClassDaysAsync(int batchId, CancellationToken cancellationToken = default)
    {
        return await new GetClassDaysAction(new DbConnectionFactory(db), new ActionLogger<TrainingActions, GetClassDaysAction>(logger)).ExecuteAsync(batchId, cancellationToken);
    }

    public async Task<PagedResult<TrainingCalendarResponse>> GetScheduleAsync(int batchId, PaginationRequest request, CancellationToken cancellationToken = default)
    {
        return await new GetScheduleAction(new DbConnectionFactory(db), new ActionLogger<TrainingActions, GetScheduleAction>(logger)).ExecuteAsync(batchId, request, cancellationToken);
    }

    public async Task<Result<BulkAttendanceRequest>> GetAttendanceForDateAsync(int batchId, DateOnly date, CancellationToken cancellationToken = default)
    {
        return await new GetAttendanceFormAction(new DbConnectionFactory(db), new ActionLogger<TrainingActions, GetAttendanceFormAction>(logger)).ExecuteAsync(batchId, date, cancellationToken);
    }

    public async Task<Result> MarkBulkAttendanceAsync(BulkAttendanceRequest request, CancellationToken cancellationToken = default)
    {
        return await new MarkAttendanceAction(new DbConnectionFactory(db), new ActionLogger<TrainingActions, MarkAttendanceAction>(logger)).ExecuteAsync(request, cancellationToken);
    }

    public async Task<PagedResult<AttendanceSummaryResponse>> GetAttendanceSummaryAsync(int batchId, PaginationRequest request, CancellationToken cancellationToken = default)
    {
        return await new GetAttendanceSummaryAction(new DbConnectionFactory(db), new ActionLogger<TrainingActions, GetAttendanceSummaryAction>(logger)).ExecuteAsync(batchId, request, cancellationToken);
    }

    public async Task<Result<List<AttendanceSummaryResponse>>> GetFullAttendanceSummaryAsync(int batchId, CancellationToken cancellationToken = default)
    {
        return await new GetFullAttendanceSummaryAction(new DbConnectionFactory(db), new ActionLogger<TrainingActions, GetFullAttendanceSummaryAction>(logger)).ExecuteAsync(batchId, cancellationToken);
    }

    public async Task<Result<BulkAttendanceRequest>> GetAttendanceForDateAsync(int batchId, string date, CancellationToken cancellationToken = default)
    {
        return await GetAttendanceForDateAsync(batchId, DateOnly.Parse(date), cancellationToken);
    }
}

internal sealed class DashboardActions(DevTrackDbContext db, ILogger<DashboardActions> logger) : IDashboardApiClient
{
    public async Task<Result<DashboardResponse>> GetDashboardDataAsync(CancellationToken cancellationToken = default)
    {
        return await new GetDashboardAction(new DbConnectionFactory(db), new ActionLogger<DashboardActions, GetDashboardAction>(logger)).ExecuteAsync(cancellationToken);
    }

    public async Task<Result<List<BatchSummaryModel>>> GetDashboardReportAsync(CancellationToken cancellationToken = default)
    {
        return await new GetDashboardReportAction(new DbConnectionFactory(db), new ActionLogger<DashboardActions, GetDashboardReportAction>(logger)).ExecuteAsync(cancellationToken);
    }

}

internal sealed class AuthActions(DevTrackDbContext db, ILogger<AuthActions> logger)
{
    public static string HashPassword(string password) => PasswordHash.HashPassword(password);

    public async Task<TblUsers?> LoginAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        var sessions = new SessionService(db, Options.Create(new AccessTokenOptions
        {
            SigningKey = AuthTestSettings.SigningKey, ExpiresMinutes = 480
        }), NullLogger<SessionService>.Instance);
        var result = await new LoginAction(db, sessions, new ActionLogger<AuthActions, LoginAction>(logger))
            .ExecuteAsync(new LoginRequest(username, password), cancellationToken);
        return result.IsSuccess ? await db.TblUsers.SingleAsync(user => user.Username == username) : null;
    }

    public async Task<string[]> GetPermissionsAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await new GetPermissionsAction(new DbConnectionFactory(db), new ActionLogger<AuthActions, GetPermissionsAction>(logger))
            .ExecuteAsync(userId, cancellationToken);
    }

    public async Task<bool> HasPermissionAsync(int userId, string permission)
    {
        return (await GetPermissionsAsync(userId)).Contains(permission);
    }

    public async Task<Result<MeResponse>> GetMeAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await new GetMeAction(new DbConnectionFactory(db), new ActionLogger<AuthActions, GetMeAction>(logger))
            .ExecuteAsync(userId, cancellationToken);
    }
}

internal sealed class ActionLogger<TScenario, TAction>(ILogger<TScenario> logger) : ILogger<TAction>
{
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => logger.BeginScope(state);
    public bool IsEnabled(LogLevel level) => logger.IsEnabled(level);
    public void Log<TState>(LogLevel level, EventId id, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        => logger.Log(level, id, state, exception, formatter);
}

internal sealed class AuthApiActions(IHttpClientFactory clients, ILogger<AuthApiActions> logger)
{
    public DevTrack.WebApp.Features.Auth.AuthModuleService Module => new(Login, Profile, Logout);

    public DevTrack.WebApp.Features.Auth.LoginApiAction Login { get; } = new(clients,
        new ActionLogger<AuthApiActions, DevTrack.WebApp.Features.Auth.LoginApiAction>(logger));
    public DevTrack.WebApp.Features.Auth.LogoutApiAction Logout { get; } = new(clients,
        new ActionLogger<AuthApiActions, DevTrack.WebApp.Features.Auth.LogoutApiAction>(logger));
    public DevTrack.WebApp.Features.Auth.MeApiAction Profile { get; } = new(clients,
        new ActionLogger<AuthApiActions, DevTrack.WebApp.Features.Auth.MeApiAction>(logger));

    public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
        => await Login.ExecuteAsync(request, cancellationToken);

    public async Task<Result<MeResponse>> GetMeAsync(CancellationToken cancellationToken)
        => await Profile.ExecuteAsync(cancellationToken);

    public async Task<Result> LogoutAsync(CancellationToken cancellationToken)
        => await Logout.ExecuteAsync(cancellationToken);
}
