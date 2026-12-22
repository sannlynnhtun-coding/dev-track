using System.Security.Claims;
using DevTrack.Features.TrainingManagement.Leaves;
using DevTrack.Api.Shared.Auth;
using DevTrack.Shared.Security;
using Microsoft.AspNetCore.Mvc;

namespace DevTrack.Api.Features.Leaves;

[ApiController, Route("api/leaves")]
public sealed class LeavesController(LeavesModuleService module) : ControllerBase
{
    [HttpGet, Permission(Permissions.TrainingRead)]
    public async Task<IActionResult> GetAsync(int batchId, CancellationToken cancellationToken)
    {
        return Ok(await module.GetLeavesAsync(batchId, cancellationToken));
    }
    [HttpPost("request"), Permission(Permissions.LeavesRequest)]
    public async Task<IActionResult> RequestAsync(LeaveRequest request, CancellationToken cancellationToken)
    {
        return Ok(await module.RequestLeaveAsync(request, cancellationToken));
    }
    [HttpPost("review"), Permission(Permissions.LeavesReview)]
    public async Task<IActionResult> ReviewAsync(LeaveReviewRequest request, CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var reviewerId))
        {
            return Unauthorized();
        }
        return Ok(await module.ReviewLeaveAsync(request, reviewerId, cancellationToken));
    }
}
