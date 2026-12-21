using DevTrack.Features.TrainingManagement.Batches;
using DevTrack.Features.TrainingManagement.Training;
using DevTrack.Shared;
using DevTrack.WebApp.Features.Batches;
using DevTrack.WebApp.Shared.Export;

namespace DevTrack.WebApp.Features.Training;

/// <summary>
/// Training workflow:
/// 1. GetAttendancePage
/// 2. GetSchedule
/// 3. GetAttendanceForm
/// 4. MarkBulkAttendance
/// 5. DownloadAttendance
/// </summary>
public sealed class TrainingModuleService(
    LoadAttendancePageAction loadAttendancePage,
    LoadScheduleAction loadSchedule,
    LoadAttendanceFormAction loadAttendanceForm,
    MarkAttendanceApiAction markAttendance,
    DownloadAttendanceAction downloadAttendance)
{
    public async Task<Result<LoadAttendancePageAction.Response>> GetAttendancePageAsync(
        LoadAttendancePageAction.Request request,
        CancellationToken cancellationToken = default)
    {
        return await loadAttendancePage.ExecuteAsync(request, cancellationToken);
    }

    public async Task<Result<LoadScheduleAction.Response>> GetScheduleAsync(
        LoadScheduleAction.Request request,
        CancellationToken cancellationToken = default)
    {
        return await loadSchedule.ExecuteAsync(request, cancellationToken);
    }

    public async Task<Result<LoadAttendanceFormAction.Response>> GetAttendanceFormAsync(
        LoadAttendanceFormAction.Request request,
        CancellationToken cancellationToken = default)
    {
        return await loadAttendanceForm.ExecuteAsync(request, cancellationToken);
    }

    public async Task<Result> MarkBulkAttendanceAsync(
        BulkAttendanceRequest request,
        CancellationToken cancellationToken = default)
    {
        return await markAttendance.ExecuteAsync(request, cancellationToken);
    }

    public async Task<Result<ReportFile>> DownloadAttendanceAsync(
        DownloadAttendanceAction.Request request,
        CancellationToken cancellationToken = default)
    {
        return await downloadAttendance.ExecuteAsync(request, cancellationToken);
    }
}
