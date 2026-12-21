using DevTrack.Shared;

namespace DevTrack.Features.TrainingManagement.Training;

/// <summary>
/// Training workflow:
/// 1. GetSchedule
/// 2. GetClassDays
/// 3. GetAttendanceForm
/// 4. MarkAttendance
/// 5. GetAttendanceSummary
/// 6. GetFullAttendanceSummary
/// </summary>
public sealed class TrainingModuleService(
    GetScheduleAction getSchedule,
    GetClassDaysAction getClassDays,
    GetAttendanceFormAction getAttendanceForm,
    MarkAttendanceAction markAttendance,
    GetAttendanceSummaryAction getAttendanceSummary,
    GetFullAttendanceSummaryAction getFullAttendanceSummary)
{
    public async Task<PagedResult<TrainingCalendarResponse>> GetScheduleAsync(
        int batchId,
        PaginationRequest request,
        CancellationToken cancellationToken = default)
    {
        return await getSchedule.ExecuteAsync(batchId, request, cancellationToken);
    }

    public async Task<Result<List<DateOnly>>> GetClassDaysAsync(
        int batchId,
        CancellationToken cancellationToken = default)
    {
        return await getClassDays.ExecuteAsync(batchId, cancellationToken);
    }

    public async Task<Result<BulkAttendanceRequest>> GetAttendanceFormAsync(
        int batchId,
        DateOnly date,
        CancellationToken cancellationToken = default)
    {
        return await getAttendanceForm.ExecuteAsync(batchId, date, cancellationToken);
    }

    public async Task<Result> MarkAttendanceAsync(
        BulkAttendanceRequest request,
        CancellationToken cancellationToken = default)
    {
        return await markAttendance.ExecuteAsync(request, cancellationToken);
    }

    public async Task<PagedResult<AttendanceSummaryResponse>> GetAttendanceSummaryAsync(
        int batchId,
        PaginationRequest request,
        CancellationToken cancellationToken = default)
    {
        return await getAttendanceSummary.ExecuteAsync(batchId, request, cancellationToken);
    }

    public async Task<Result<List<AttendanceSummaryResponse>>> GetFullAttendanceSummaryAsync(
        int batchId,
        CancellationToken cancellationToken = default)
    {
        return await getFullAttendanceSummary.ExecuteAsync(batchId, cancellationToken);
    }
}
