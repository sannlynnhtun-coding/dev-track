using DevTrack.WebApp.Shared.Http;
using DevTrack.Features.TrainingManagement.Training;
using DevTrack.Shared;

namespace DevTrack.WebApp.Features.Training;

public class TrainingApiClient : ApiClientBase, ITrainingApiClient
{
    public TrainingApiClient(IHttpClientFactory httpClientFactory, ILogger<TrainingApiClient> logger)
        : base(httpClientFactory, logger)
    {
    }

    public async Task<Result<List<DateOnly>>> GetClassDaysAsync(int batchId, CancellationToken cancellationToken = default)
    {
        return await GetAsync<Result<List<DateOnly>>>($"/api/training/batch/{batchId}/class-days", Result<List<DateOnly>>.Failure, cancellationToken);
    }

    public async Task<PagedResult<TrainingCalendarResponse>> GetScheduleAsync(int batchId, PaginationRequest request, CancellationToken cancellationToken = default)
    {
        return await GetAsync<PagedResult<TrainingCalendarResponse>>(WithPagination($"/api/training/batch/{batchId}/schedule", request), PagedResult<TrainingCalendarResponse>.Failure, cancellationToken);
    }

    public async Task<Result<BulkAttendanceRequest>> GetAttendanceForDateAsync(int batchId, DateOnly date, CancellationToken cancellationToken = default)
    {
        return await GetAsync<Result<BulkAttendanceRequest>>($"/api/training/batch/{batchId}/attendance/{date:yyyy-MM-dd}", Result<BulkAttendanceRequest>.Failure, cancellationToken);
    }

    public async Task<Result> MarkBulkAttendanceAsync(BulkAttendanceRequest request, CancellationToken cancellationToken = default)
    {
        return await PostAsync<BulkAttendanceRequest, Result>("/api/training/attendance/bulk", request, Result.Failure, cancellationToken);
    }

    public async Task<PagedResult<AttendanceSummaryResponse>> GetAttendanceSummaryAsync(int batchId, PaginationRequest request, CancellationToken cancellationToken = default)
    {
        return await GetAsync<PagedResult<AttendanceSummaryResponse>>(WithPagination($"/api/training/batch/{batchId}/summary", request), PagedResult<AttendanceSummaryResponse>.Failure, cancellationToken);
    }

    public async Task<Result<List<AttendanceSummaryResponse>>> GetFullAttendanceSummaryAsync(int batchId, CancellationToken cancellationToken = default)
    {
        return await GetAsync<Result<List<AttendanceSummaryResponse>>>($"/api/training/batch/{batchId}/summary/full", Result<List<AttendanceSummaryResponse>>.Failure, cancellationToken);
    }
}
