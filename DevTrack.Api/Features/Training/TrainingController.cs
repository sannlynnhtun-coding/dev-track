using DevTrack.Api.Shared.Auth;
using DevTrack.Shared.Security;
using DevTrack.Features.TrainingManagement.Training;
using DevTrack.Shared;
using Microsoft.AspNetCore.Mvc;

namespace DevTrack.Api.Features.Training;

[ApiController]
[Route("api/[controller]")]
public class TrainingController(TrainingModuleService module) : ControllerBase
{
    [HttpGet("batch/{batchId}/class-days")]
    [Permission(Permissions.TrainingRead)]
    public async Task<IActionResult> GetClassDaysAsync(
        int batchId,
        CancellationToken cancellationToken)
    {
        var result = await module.GetClassDaysAsync(batchId, cancellationToken);
        return Ok(result);
    }

    [HttpGet("batch/{batchId}/schedule")]
    [Permission(Permissions.TrainingRead)]
    public async Task<IActionResult> GetScheduleAsync(
        int batchId,
        [FromQuery] PaginationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await module.GetScheduleAsync(batchId, request, cancellationToken);
        return Ok(result);
    }

    [HttpGet("batch/{batchId}/attendance/{date}")]
    [Permission(Permissions.TrainingRead)]
    public async Task<IActionResult> GetAttendanceAsync(
        int batchId,
        string date,
        CancellationToken cancellationToken)
    {
        if (DateOnly.TryParse(date, out var targetDate))
        {
            var result = await module.GetAttendanceFormAsync(batchId, targetDate, cancellationToken);
            return Ok(result);
        }
        return BadRequest("Invalid date format.");
    }

    [HttpPost("attendance/bulk")]
    [Permission(Permissions.TrainingWrite)]
    public async Task<IActionResult> MarkBulkAttendanceAsync(
        BulkAttendanceRequest request,
        CancellationToken cancellationToken)
    {
        var result = await module.MarkAttendanceAsync(request, cancellationToken);
        return Ok(result);
    }

    [HttpGet("batch/{batchId}/summary")]
    [Permission(Permissions.TrainingRead)]
    public async Task<IActionResult> GetAttendanceSummaryAsync(
        int batchId,
        [FromQuery] PaginationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await module.GetAttendanceSummaryAsync(batchId, request, cancellationToken);
        return Ok(result);
    }

    [HttpGet("batch/{batchId}/summary/full")]
    [Permission(Permissions.TrainingRead)]
    public async Task<IActionResult> GetFullAttendanceSummaryAsync(
        int batchId,
        CancellationToken cancellationToken)
    {
        var result = await module.GetFullAttendanceSummaryAsync(batchId, cancellationToken);
        return Ok(result);
    }
}
