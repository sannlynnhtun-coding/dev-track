using DevTrack.Shared;
using DevTrack.WebApp.Features.Batches;
using DevTrack.WebApp.Shared;
using DevTrack.WebApp.Shared.Export;

namespace DevTrack.WebApp.Features.Training;

public sealed class DownloadAttendanceAction(ITrainingApiClient trainingApi, IBatchApiClient batchApi, ILogger<DownloadAttendanceAction> logger)
{
    public sealed record Request(int BatchId);

    public async Task<Result<ReportFile>> ExecuteAsync(Request request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => DownloadAttendanceAction started.");
        try
        {
            if (request is null)
            {
                logger.LogWarning("ExecuteAsync => A request is required.");
                return Result<ReportFile>.Failure("A request is required.");
            }

            var summary = await trainingApi.GetFullAttendanceSummaryAsync(request.BatchId, cancellationToken);
            if (summary.IsFailure)
            {
                logger.LogWarning("ExecuteAsync => Attendance report rejected. Reason={Reason}", summary.Message);
                return Result<ReportFile>.Failure(summary.Message);
            }

            var batch = await batchApi.GetBatchByIdAsync(request.BatchId, cancellationToken);
            if (batch.IsFailure)
            {
                logger.LogWarning("ExecuteAsync => Batch lookup rejected. Reason={Reason}", batch.Message);
                return Result<ReportFile>.Failure(batch.Message, ScreenErrors.NotFound);
            }

            var builder = new System.Text.StringBuilder();
            builder.AppendLine("Developer Code,Full Name,Total Classes,Present,Absent,Leave,Attendance %,Status");
            foreach (var item in summary.Data!)
            {
                builder.Append(Csv.Escape(item.DeveloperCode)).Append(',');
                builder.Append(Csv.Escape(item.FullName)).Append(',');
                builder.Append(FormattableString.Invariant(
                    $"{item.TotalClasses},{item.PresentDays},{item.AbsentDays},{item.LeaveDays},{item.AttendancePercent}%,"));
                builder.AppendLine(Csv.Escape(item.Status));
            }

            var content = System.Text.Encoding.UTF8.GetBytes(builder.ToString());
            var fileName = $"Attendance_Report_{batch.Data!.BatchName}_{DateTime.Now:yyyyMMdd}.csv";
            logger.LogInformation("ExecuteAsync => Attendance report created. BatchId={BatchId}", request.BatchId);
            return Result<ReportFile>.Success(new ReportFile(content, fileName));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => DownloadAttendanceAction failed.");
            return Result<ReportFile>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
