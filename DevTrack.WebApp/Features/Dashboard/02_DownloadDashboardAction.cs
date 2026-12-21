using DevTrack.Shared;
using DevTrack.WebApp.Shared.Export;

namespace DevTrack.WebApp.Features.Dashboard;

public sealed class DownloadDashboardAction(IDashboardApiClient dashboardApi, ILogger<DownloadDashboardAction> logger)
{
    public async Task<Result<ReportFile>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => DownloadDashboardAction started.");
        try
        {
            var report = await dashboardApi.GetDashboardReportAsync(cancellationToken);
            if (report.IsFailure)
            {
                logger.LogWarning("ExecuteAsync => Dashboard report rejected. Reason={Reason}", report.Message);
                return Result<ReportFile>.Failure(report.Message);
            }

            var builder = new System.Text.StringBuilder();
            builder.AppendLine("Batch Name,Mentor,Developers");
            foreach (var item in report.Data!)
            {
                builder.AppendLine(FormattableString.Invariant(
                    $"{Csv.Escape(item.BatchName)},{Csv.Escape(item.MentorName)},{item.DeveloperCount}"));
            }

            var content = System.Text.Encoding.UTF8.GetBytes(builder.ToString());
            var fileName = $"Dashboard_Report_{DateTime.Now:yyyyMMdd}.csv";
            logger.LogInformation("ExecuteAsync => Dashboard report created.");
            return Result<ReportFile>.Success(new ReportFile(content, fileName));
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => DownloadDashboardAction failed.");
            return Result<ReportFile>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
