namespace DevTrack.Domain.Tests;

public class ModuleEntryPointTests
{
    [Theory]
    [InlineData(typeof(DevTrack.Api.Shared.Auth.PermissionFilter))]
    [InlineData(typeof(DevTrack.WebApp.Shared.Auth.PermissionFilter))]
    [InlineData(typeof(DevTrack.Api.Features.Auth.AuthController))]
    [InlineData(typeof(DevTrack.Api.Features.Auth.MeController))]
    [InlineData(typeof(DevTrack.Api.Features.Batches.BatchesController))]
    [InlineData(typeof(DevTrack.Api.Features.Dashboard.DashboardController))]
    [InlineData(typeof(DevTrack.Api.Features.Developers.DevelopersController))]
    [InlineData(typeof(DevTrack.Api.Features.Health.HealthController))]
    [InlineData(typeof(DevTrack.Api.Features.Training.TrainingController))]
    [InlineData(typeof(DevTrack.WebApp.Features.Auth.AccountController))]
    [InlineData(typeof(DevTrack.WebApp.Features.Batches.BatchesController))]
    [InlineData(typeof(DevTrack.WebApp.Features.Dashboard.HomeController))]
    [InlineData(typeof(DevTrack.WebApp.Features.Developers.DevelopersController))]
    [InlineData(typeof(DevTrack.WebApp.Features.Training.AttendanceController))]
    [InlineData(typeof(DevTrack.Api.Features.Calendar.CalendarController))]
    [InlineData(typeof(DevTrack.Api.Features.Assignments.AssignmentsController))]
    [InlineData(typeof(DevTrack.Api.Features.Leaves.LeavesController))]
    [InlineData(typeof(DevTrack.WebApp.Features.Calendar.CalendarController))]
    [InlineData(typeof(DevTrack.WebApp.Features.Assignments.AssignmentsController))]
    [InlineData(typeof(DevTrack.WebApp.Features.Leaves.LeavesController))]
    [InlineData(typeof(DevTrack.Api.Features.Administration.AdministrationController))]
    [InlineData(typeof(DevTrack.WebApp.Features.Administration.AdministrationController))]
    public void EntryPoints_UseOneFeatureModuleInsteadOfActionsOrTransport(Type controller)
    {
        var constructor = Assert.Single(controller.GetConstructors());
        var dependencies = constructor.GetParameters();

        Assert.Single(dependencies, parameter => parameter.ParameterType.Name.EndsWith("ModuleService", StringComparison.Ordinal));
        Assert.DoesNotContain(dependencies, parameter => parameter.ParameterType.Name.EndsWith("Action", StringComparison.Ordinal));
        Assert.DoesNotContain(dependencies, parameter => parameter.ParameterType.Name.EndsWith("ApiClient", StringComparison.Ordinal));
        Assert.DoesNotContain(controller.GetMethods().SelectMany(method => method.GetParameters()),
            parameter => parameter.ParameterType.Name.EndsWith("Action", StringComparison.Ordinal));
    }
}
