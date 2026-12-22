using DevTrack.Features.Health;
using DevTrack.Domain.Shared.Auth;
using DevTrack.Features.Access.Auth;
using DevTrack.Features.TrainingManagement.Batches;
using DevTrack.Features.TrainingManagement.Dashboard;
using DevTrack.Features.TrainingManagement.Developers;
using DevTrack.Features.TrainingManagement.Training;
using Microsoft.Extensions.DependencyInjection;

namespace DevTrack.Domain;

public static class FeatureManager
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        #region Access actions and shared sessions

        services.AddScoped<DatabaseSetup>();
        services.AddScoped<LoginAction>();
        services.AddScoped<GetMeAction>();
        services.AddScoped<GetPermissionsAction>();
        services.AddScoped<CheckPermissionsAction>();
        services.AddScoped<SessionService>();

        #endregion

        #region Training management actions

        services.AddScoped<CreateBatchAction>();
        services.AddScoped<GetBatchAction>();
        services.AddScoped<GetBatchDevelopersAction>();
        services.AddScoped<GetBatchesAction>();
        services.AddScoped<UpdateAssignmentsAction>();
        services.AddScoped<GetDashboardAction>();
        services.AddScoped<GetDashboardReportAction>();
        services.AddScoped<CreateDeveloperAction>();
        services.AddScoped<GetDeveloperAction>();
        services.AddScoped<GetDevelopersAction>();
        services.AddScoped<GetAttendanceFormAction>();
        services.AddScoped<GetAttendanceSummaryAction>();
        services.AddScoped<GetClassDaysAction>();
        services.AddScoped<GetFullAttendanceSummaryAction>();
        services.AddScoped<GetScheduleAction>();
        services.AddScoped<MarkAttendanceAction>();
        services.AddScoped<DevTrack.Domain.Shared.Database.DbConnectionFactory>();

        #endregion

        services.AddScoped<AuthModuleService>();
        services.AddScoped<BatchesModuleService>();
        services.AddScoped<DevelopersModuleService>();
        services.AddScoped<DashboardModuleService>();
        services.AddScoped<TrainingModuleService>();
        services.AddScoped<HealthModuleService>();
        services.AddScoped<LogoutAction>();
        services.AddScoped<GetHealthAction>();
        services.AddScoped<CheckReadinessAction>();

        services.AddScoped<DevTrack.Features.TrainingManagement.Calendar.CalendarModuleService>();
        services.AddScoped<DevTrack.Features.TrainingManagement.Calendar.GetCalendarDayAction>();
        services.AddScoped<DevTrack.Features.TrainingManagement.Calendar.UpdateCalendarDayAction>();

        services.AddScoped<DevTrack.Features.TrainingManagement.Assignments.AssignmentsModuleService>();
        services.AddScoped<DevTrack.Features.TrainingManagement.Assignments.GetAssignmentsAction>();
        services.AddScoped<DevTrack.Features.TrainingManagement.Assignments.SubmitAssignmentAction>();
        services.AddScoped<DevTrack.Features.TrainingManagement.Assignments.ReviewAssignmentAction>();

        services.AddScoped<DevTrack.Features.TrainingManagement.Leaves.LeavesModuleService>();
        services.AddScoped<DevTrack.Features.TrainingManagement.Leaves.GetLeavesAction>();
        services.AddScoped<DevTrack.Features.TrainingManagement.Leaves.RequestLeaveAction>();
        services.AddScoped<DevTrack.Features.TrainingManagement.Leaves.ReviewLeaveAction>();

        services.AddScoped<DevTrack.Features.TrainingManagement.Administration.AdministrationModuleService>();
        services.AddScoped<DevTrack.Features.TrainingManagement.Administration.GetAdministrationAction>();
        services.AddScoped<DevTrack.Features.TrainingManagement.Administration.SaveUserAction>();
        services.AddScoped<DevTrack.Features.TrainingManagement.Administration.SaveRoleAction>();

        return services;
    }
}
