using System.Data;
using Dapper;
using DevTrack.Domain.Shared.Attendance;
using DevTrack.Domain.Shared.Database;
using DevTrack.Shared;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Developers;

public sealed class GetDeveloperAction(DbConnectionFactory connections, ILogger<GetDeveloperAction> logger)
{
    public async Task<Result<DeveloperDetailResponse>> ExecuteAsync(int id, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => GetDeveloper started. DeveloperId={DeveloperId}", id);
        try
        {
            await using var connection = connections.CreateConnection();
            using var results = await connection.QueryMultipleAsync(new CommandDefinition(
                DatabaseQueries.Get("GetDeveloperDetails"), new { DeveloperId = id },
                commandType: CommandType.Text, cancellationToken: cancellationToken));
            var row = await results.ReadSingleOrDefaultAsync<DeveloperRow>();
            if (row is null)
            {
                logger.LogWarning("ExecuteAsync => Developer not found. DeveloperId={DeveloperId}", id);
                return Result<DeveloperDetailResponse>.Failure("Developer not found.");
            }

            var batch = await results.ReadSingleOrDefaultAsync<BatchRow>();
            var counts = await results.ReadSingleAsync<AttendanceCounts>();
            var attendance = await results.ReadAsync<AttendanceRow>();
            var developer = new DeveloperDetailResponse
            {
                Id = row.Id,
                FullName = row.FullName,
                DeveloperCode = row.DeveloperCode,
                Email = row.Email,
                Phone = row.Phone,
                IsActive = row.IsActive,
                CreatedAt = row.CreatedAt
            };
            if (batch is not null)
            {
                developer.CurrentBatch = new DeveloperBatchSummary
                {
                    BatchId = batch.BatchId,
                    BatchName = batch.BatchName,
                    MentorName = batch.MentorName,
                    StartDate = batch.StartDate,
                    EndDate = batch.EndDate,
                    MinAttendancePercent = batch.MinAttendancePercent
                };
                var metrics = AttendanceMetrics.Calculate(counts, batch.MinAttendancePercent);
                developer.Attendance = new DeveloperAttendanceSummary
                {
                    TotalClasses = counts.TotalClasses,
                    PresentDays = metrics.PresentDays,
                    AbsentDays = metrics.AbsentDays,
                    LeaveDays = metrics.LeaveDays,
                    LateDays = metrics.LateDays,
                    AttendancePercent = metrics.AttendancePercent,
                    Status = metrics.Status
                };
                developer.RecentAttendance = attendance.Select(record => new DeveloperAttendanceRecordResponse
                {
                    TrainingDate = record.TrainingDate, Status = record.Status, Remark = record.Remark
                }).ToList();
            }

            logger.LogInformation("ExecuteAsync => Developer loaded. DeveloperId={DeveloperId}", id);
            return Result<DeveloperDetailResponse>.Success(developer);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => GetDeveloper failed. DeveloperId={DeveloperId}", id);
            return Result<DeveloperDetailResponse>.Failure("Unable to complete the operation. Please try again.");
        }
    }

}
