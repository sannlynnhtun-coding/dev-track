using DevTrack.Features.TrainingManagement.Assignments;
using DevTrack.Api.Shared.Auth;
using DevTrack.Shared.Security;
using Microsoft.AspNetCore.Mvc;

namespace DevTrack.Api.Features.Assignments;

[ApiController, Route("api/assignments")]
public sealed class AssignmentsController(AssignmentsModuleService module) : ControllerBase
{
    [HttpGet, Permission(Permissions.TrainingRead)]
    public async Task<IActionResult> GetAsync(int batchId, CancellationToken cancellationToken)
    {
        return Ok(await module.GetAssignmentsAsync(batchId, cancellationToken));
    }
    [HttpPost("submit"), Permission(Permissions.AssignmentsRecord)]
    public async Task<IActionResult> SubmitAsync(AssignmentRequest request, CancellationToken cancellationToken)
    {
        return Ok(await module.SubmitAssignmentAsync(request, cancellationToken));
    }
    [HttpPost("review"), Permission(Permissions.AssignmentsReview)]
    public async Task<IActionResult> ReviewAsync(AssignmentReviewRequest request, CancellationToken cancellationToken)
    {
        return Ok(await module.ReviewAssignmentAsync(request, cancellationToken));
    }
}
