using DevTrack.Features.TrainingManagement.Leaves;
using DevTrack.WebApp.Shared.Auth;
using DevTrack.Shared.Security;
using Microsoft.AspNetCore.Mvc;

namespace DevTrack.WebApp.Features.Leaves;

public sealed class LeavesController(LeavesModuleService module) : Controller
{
    [HttpGet, Permission(Permissions.TrainingRead), ActionName("Index")]
    public async Task<IActionResult> IndexAsync(int batchId, CancellationToken cancellationToken)
    {
        var result = await module.GetLeavesAsync(batchId, cancellationToken);
        return result.IsSuccess ? View(result.Data) : StatusCode(502);
    }
    [HttpPost, Permission(Permissions.LeavesRequest), ActionName("Request")]
    public async Task<IActionResult> RequestAsync(LeaveRequest request, CancellationToken cancellationToken)
    {
        var result = await module.RequestLeaveAsync(request, cancellationToken);
        TempData[result.IsSuccess ? "WorkflowSuccess" : "WorkflowError"] = result.Message;
        return RedirectToAction("Index", new { request.BatchId });
    }
    [HttpPost, Permission(Permissions.LeavesReview), ActionName("Review")]
    public async Task<IActionResult> ReviewAsync(LeaveReviewRequest request, int batchId, CancellationToken cancellationToken)
    {
        var result = await module.ReviewLeaveAsync(request, cancellationToken);
        TempData[result.IsSuccess ? "WorkflowSuccess" : "WorkflowError"] = result.Message;
        return RedirectToAction("Index", new { batchId });
    }
}
