using DevTrack.Features.TrainingManagement.Training;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Training;

public interface ITrainingApiClient
{
    Task<Result<List<DateOnly>>> GetClassDaysAsync(int batchId, CancellationToken cancellationToken = default);

    Task<PagedResult<TrainingCalendarResponse>> GetScheduleAsync(int batchId, PaginationRequest request, CancellationToken cancellationToken = default);

    Task<Result<BulkAttendanceRequest>> GetAttendanceForDateAsync(int batchId, DateOnly date, CancellationToken cancellationToken = default);

    Task<Result> MarkBulkAttendanceAsync(BulkAttendanceRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<AttendanceSummaryResponse>> GetAttendanceSummaryAsync(int batchId, PaginationRequest request, CancellationToken cancellationToken = default);

    Task<Result<List<AttendanceSummaryResponse>>> GetFullAttendanceSummaryAsync(int batchId, CancellationToken cancellationToken = default);
}
