using DevTrack.Shared.Logging;
using DevTrack.WebApp.Shared.Http;
using DevTrack.WebApp.Features.Batches;
using DevTrack.WebApp.Features.Developers;
using DevTrack.WebApp.Features.Training;
using DevTrack.WebApp.Features.Dashboard;
using DevTrack.WebApp.Shared.Auth;
using DevTrack.WebApp.Features.Auth;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Serilog;

SerilogSetup.Configure("DevTrack.WebApp");

try
{
    Log.Information("Main => DevTrack.WebApp starting.");
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog();

    // Add services to the container.
    builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
        .AddCookie(options =>
        {
            options.LoginPath = "/Account/Login";
            options.LogoutPath = "/Account/Logout";
            options.AccessDeniedPath = "/Account/Denied";
            options.ExpireTimeSpan = TimeSpan.FromHours(8);
            options.SlidingExpiration = true;
        });

    builder.Services.AddAuthorization();

    builder.Services.AddControllersWithViews(options =>
    {
        options.Filters.Add(new AuthorizeFilter());
        options.Filters.Add<PermissionFilter>();
        options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    });

    builder.Services.Configure<Microsoft.AspNetCore.Mvc.Razor.RazorViewEngineOptions>(options =>
    {
        options.ViewLocationFormats.Insert(0, "/Features/Batches/Views/{1}/{0}.cshtml");
        options.ViewLocationFormats.Insert(0, "/Features/Developers/Views/{1}/{0}.cshtml");
        options.ViewLocationFormats.Insert(0, "/Features/Training/Views/{1}/{0}.cshtml");
        options.ViewLocationFormats.Insert(0, "/Features/Dashboard/Views/{1}/{0}.cshtml");
        options.ViewLocationFormats.Insert(0, "/Features/Auth/Views/{1}/{0}.cshtml");
        options.ViewLocationFormats.Insert(0, "/Features/Calendar/Views/{1}/{0}.cshtml");
        options.ViewLocationFormats.Insert(0, "/Features/Assignments/Views/{1}/{0}.cshtml");
        options.ViewLocationFormats.Insert(0, "/Features/Leaves/Views/{1}/{0}.cshtml");
        options.ViewLocationFormats.Insert(0, "/Features/Administration/Views/{1}/{0}.cshtml");
    });

    builder.Services.AddHttpContextAccessor();
    builder.Services.AddScoped<LoginApiAction>();
    builder.Services.AddScoped<MeApiAction>();
    builder.Services.AddScoped<LogoutApiAction>();
    builder.Services.AddScoped<CurrentUser>();
    builder.Services.AddTransient<TokenSendHandler>();

    var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"] ?? "https://localhost:7267";

    // Register HTTP API clients
    builder.Services.AddHttpClient(ApiClientBase.ClientName, client =>
    {
        client.BaseAddress = new Uri(apiBaseUrl);
    })
    .AddHttpMessageHandler<TokenSendHandler>();

    builder.Services.AddScoped<IBatchApiClient, BatchApiClient>();
    builder.Services.AddScoped<IDeveloperApiClient, DeveloperApiClient>();
    builder.Services.AddScoped<ITrainingApiClient, TrainingApiClient>();
    builder.Services.AddScoped<IDashboardApiClient, DashboardApiClient>();

    builder.Services.AddScoped<LoadAttendancePageAction>();
    builder.Services.AddScoped<LoadScheduleAction>();
    builder.Services.AddScoped<LoadAttendanceFormAction>();
    builder.Services.AddScoped<DownloadAttendanceAction>();
    builder.Services.AddScoped<LoadAssignmentsAction>();
    builder.Services.AddScoped<DownloadDashboardAction>();

    builder.Services.AddScoped<AuthModuleService>();
    builder.Services.AddScoped<BatchesModuleService>();
    builder.Services.AddScoped<GetBatchesApiAction>();
    builder.Services.AddScoped<CreateBatchApiAction>();
    builder.Services.AddScoped<UpdateAssignmentsApiAction>();
    builder.Services.AddScoped<DevelopersModuleService>();
    builder.Services.AddScoped<GetDevelopersApiAction>();
    builder.Services.AddScoped<GetDeveloperApiAction>();
    builder.Services.AddScoped<CreateDeveloperApiAction>();
    builder.Services.AddScoped<DashboardModuleService>();
    builder.Services.AddScoped<GetDashboardApiAction>();
    builder.Services.AddScoped<TrainingModuleService>();
    builder.Services.AddScoped<MarkAttendanceApiAction>();

    builder.Services.AddScoped<DevTrack.WebApp.Features.Calendar.CalendarApiClient>();
    builder.Services.AddScoped<DevTrack.WebApp.Features.Calendar.CalendarModuleService>();
    builder.Services.AddScoped<DevTrack.WebApp.Features.Calendar.GetCalendarDayAction>();
    builder.Services.AddScoped<DevTrack.WebApp.Features.Calendar.UpdateCalendarDayAction>();

    builder.Services.AddScoped<DevTrack.WebApp.Features.Assignments.AssignmentsApiClient>();
    builder.Services.AddScoped<DevTrack.WebApp.Features.Assignments.AssignmentsModuleService>();
    builder.Services.AddScoped<DevTrack.WebApp.Features.Assignments.GetAssignmentsAction>();
    builder.Services.AddScoped<DevTrack.WebApp.Features.Assignments.SubmitAssignmentAction>();
    builder.Services.AddScoped<DevTrack.WebApp.Features.Assignments.ReviewAssignmentAction>();

    builder.Services.AddScoped<DevTrack.WebApp.Features.Leaves.LeavesApiClient>();
    builder.Services.AddScoped<DevTrack.WebApp.Features.Leaves.LeavesModuleService>();
    builder.Services.AddScoped<DevTrack.WebApp.Features.Leaves.GetLeavesAction>();
    builder.Services.AddScoped<DevTrack.WebApp.Features.Leaves.RequestLeaveAction>();
    builder.Services.AddScoped<DevTrack.WebApp.Features.Leaves.ReviewLeaveAction>();

    builder.Services.AddScoped<DevTrack.WebApp.Features.Administration.AdministrationApiClient>();
    builder.Services.AddScoped<DevTrack.WebApp.Features.Administration.AdministrationModuleService>();
    builder.Services.AddScoped<DevTrack.WebApp.Features.Administration.GetAdministrationAction>();
    builder.Services.AddScoped<DevTrack.WebApp.Features.Administration.SaveUserAction>();
    builder.Services.AddScoped<DevTrack.WebApp.Features.Administration.SaveRoleAction>();

    var app = builder.Build();
    app.UseSerilogRequestLogging();


    // Configure the HTTP request pipeline.
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Home/Error");
        app.UseHsts();
    }

    app.UseHttpsRedirection();
    app.UseStaticFiles();

    app.UseRouting();

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

    app.Run();

}
catch (Exception exception) when (exception is not OperationCanceledException)
{
    Log.Fatal(exception, "Main => DevTrack.WebApp terminated unexpectedly.");
    throw;
}
finally
{
    await Log.CloseAndFlushAsync();
}
