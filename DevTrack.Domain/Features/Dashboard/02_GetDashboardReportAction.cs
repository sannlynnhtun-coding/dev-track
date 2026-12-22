using System.Data;
using Dapper;
using DevTrack.Domain.Shared.Database;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Dashboard;

public sealed class GetDashboardReportAction(DbConnectionFactory connections, ILogger<GetDashboardReportAction> logger)
{
    public async Task<Result<List<BatchSummaryModel>>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => GetDashboardReport started.");
        try
        {
            await using var connection = connections.CreateConnection();
            var rows = (await connection.QueryAsync<BatchSummaryRow>(new CommandDefinition(
                DatabaseQueries.Get("GetDashboardReport"), null, commandType: CommandType.Text, cancellationToken: cancellationToken))).Select(row => row.ToResponse()).ToList();
            logger.LogInformation("ExecuteAsync => GetDashboardReport completed. Count={Count}", rows.Count);
            return Result<List<BatchSummaryModel>>.Success(rows);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => GetDashboardReport failed.");
            return Result<List<BatchSummaryModel>>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
