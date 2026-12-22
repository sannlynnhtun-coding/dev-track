using DevTrack.Features.TrainingManagement.Assignments;
using DevTrack.WebApp.Shared.Auth;
using DevTrack.Shared.Security;
using Microsoft.AspNetCore.Mvc;

namespace DevTrack.WebApp.Features.Assignments;

public sealed class AssignmentsController(AssignmentsModuleService module) : Controller
{
    [HttpGet, Permission(Permissions.TrainingRead), ActionName("Index")]
    public async Task<IActionResult> IndexAsync(int batchId, CancellationToken cancellationToken)
    {
        var result = await module.GetAssignmentsAsync(batchId, cancellationToken);
        return result.IsSuccess ? View(result.Data) : StatusCode(502);
    }
    [HttpPost, Permission(Permissions.AssignmentsRecord), ActionName("Submit")]
    public async Task<IActionResult> SubmitAsync(AssignmentRequest request, CancellationToken cancellationToken)
    {
        var result = await module.SubmitAssignmentAsync(request, cancellationToken);
        TempData[result.IsSuccess ? "WorkflowSuccess" : "WorkflowError"] = result.Message;
        return RedirectToAction("Index", new { request.BatchId });
    }
    [HttpPost, Permission(Permissions.AssignmentsReview), ActionName("Review")]
    public async Task<IActionResult> ReviewAsync(AssignmentReviewRequest request, int batchId, CancellationToken cancellationToken)
    {
        var result = await module.ReviewAssignmentAsync(request, cancellationToken);
        TempData[result.IsSuccess ? "WorkflowSuccess" : "WorkflowError"] = result.Message;
        return RedirectToAction("Index", new { batchId });
    }
}
