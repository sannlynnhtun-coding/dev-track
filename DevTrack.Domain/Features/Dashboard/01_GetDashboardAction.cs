using System.Data;
using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Dashboard;

public sealed class GetDashboardAction(DbConnectionFactory connections, ILogger<GetDashboardAction> logger)
{
    public async Task<Result<DashboardResponse>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => GetDashboard started.");
        try
        {
            await using var connection = connections.CreateConnection();
            using var results = await connection.QueryMultipleAsync(new CommandDefinition(
                DatabaseQueries.Get("GetDashboard"), new { Today = DateTime.Today }, commandType: CommandType.Text, cancellationToken: cancellationToken));
            var totals = await results.ReadSingleAsync<DashboardTotals>();
            var dashboard = new DashboardResponse
            {
                TotalBatches = totals.TotalBatches,
                TotalDevelopers = totals.TotalDevelopers,
                ActiveBatches = totals.ActiveBatches,
                OverallAttendanceRate = totals.OverallAttendanceRate
            };
            dashboard.RecentBatches = (await results.ReadAsync<BatchSummaryRow>()).Select(row => row.ToResponse()).ToList();
            dashboard.AttendanceTrends = (await results.ReadAsync<AttendanceTrendRow>()).Select(row => new AttendanceTrendModel
                {
                    Date = row.Date,
                    PresentCount = row.PresentCount
                }).ToList();
            logger.LogInformation("ExecuteAsync => Dashboard loaded.");
            return Result<DashboardResponse>.Success(dashboard);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => GetDashboard failed.");
            return Result<DashboardResponse>.Failure("Unable to complete the operation. Please try again.");
        }
    }

}
