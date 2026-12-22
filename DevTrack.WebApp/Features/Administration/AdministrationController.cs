using DevTrack.Features.TrainingManagement.Administration;
using DevTrack.WebApp.Shared.Auth;
using DevTrack.Shared.Security;
using Microsoft.AspNetCore.Mvc;

namespace DevTrack.WebApp.Features.Administration;

[Permission(Permissions.AdministrationManage)]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class AdministrationController(AdministrationModuleService module) : Controller
{
    [HttpGet, ActionName("Index")]
    public async Task<IActionResult> IndexAsync(CancellationToken cancellationToken)
    {
        var result=await module.GetAdministrationAsync(cancellationToken);
        return result.IsSuccess ? View(result.Data) : StatusCode(502);
    }
    [HttpPost, ActionName("SaveUser")]
    public async Task<IActionResult> SaveUserAsync(SaveUserRequest request, CancellationToken cancellationToken)
    {
        var result=await module.SaveUserAsync(request,cancellationToken);
        TempData[result.IsSuccess ? "WorkflowSuccess" : "WorkflowError"]=result.Message;
        return RedirectToAction("Index");
    }
    [HttpPost, ActionName("SaveRole")]
    public async Task<IActionResult> SaveRoleAsync(SaveRoleRequest request, CancellationToken cancellationToken)
    {
        var result=await module.SaveRoleAsync(request,cancellationToken);
        TempData[result.IsSuccess ? "WorkflowSuccess" : "WorkflowError"]=result.Message;
        return RedirectToAction("Index");
    }
}
