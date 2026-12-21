using DevTrack.Api.Shared.Auth;
using DevTrack.Shared.Security;
using DevTrack.Features.TrainingManagement.Batches;
using DevTrack.Shared;
using Microsoft.AspNetCore.Mvc;

namespace DevTrack.Api.Features.Batches;

[ApiController]
[Route("api/[controller]")]
public class BatchesController(BatchesModuleService module) : ControllerBase
{
    [HttpGet]
    [Permission(Permissions.BatchesRead)]
    public async Task<IActionResult> GetBatchesAsync(
        [FromQuery] PaginationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await module.GetBatchesAsync(request, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Permission(Permissions.BatchesRead)]
    public async Task<IActionResult> GetBatchByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await module.GetBatchAsync(id, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [Permission(Permissions.BatchesWrite)]
    public async Task<IActionResult> CreateBatchAsync(
        [FromBody] BatchRequest request,
        CancellationToken cancellationToken)
    {
        var result = await module.CreateBatchAsync(request, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id}/developers")]
    [Permission(Permissions.BatchesRead)]
    public async Task<IActionResult> GetBatchDevelopersAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await module.GetBatchDevelopersAsync(id, cancellationToken);
        return Ok(result);
    }

    [HttpPost("{id}/assignments")]
    [Permission(Permissions.BatchesWrite)]
    public async Task<IActionResult> UpdateAssignmentsAsync(
        int id,
        [FromBody] List<int> selectedDeveloperIds,
        CancellationToken cancellationToken)
    {
        var result = await module.UpdateAssignmentsAsync(id, selectedDeveloperIds, cancellationToken);
        return Ok(result);
    }
}
