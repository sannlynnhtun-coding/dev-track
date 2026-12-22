using DevTrack.Shared.Logging;
using Microsoft.OpenApi;
using DevTrack.Domain;
using DevTrack.Database.Entities;
using DevTrack.Shared.Security;
using Microsoft.EntityFrameworkCore;
using Serilog;

SerilogSetup.Configure("DevTrack.Api");

try
{
    Log.Information("Main => DevTrack.Api starting.");
    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog();

    // Add services to the container.
    builder.Services.AddOptions<AccessTokenOptions>()
        .Bind(builder.Configuration.GetSection(AccessTokenOptions.SectionName))
        .Validate(options => options.ExpiresMinutes > 0, "AccessToken:ExpiresMinutes must be positive.")
        .ValidateOnStart();

    builder.Services.AddAuthentication(DevTrack.Api.Shared.Auth.TokenCheckHandler.SchemeName)
        .AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions, DevTrack.Api.Shared.Auth.TokenCheckHandler>(
            DevTrack.Api.Shared.Auth.TokenCheckHandler.SchemeName, _ => { });

    builder.Services.AddAuthorization();
    builder.Services.AddSingleton<DevTrack.Api.Shared.Auth.TokenSetup>();

    builder.Services.AddProblemDetails();
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Paste the accessToken from login. Do not include the Bearer prefix."
        });
        options.OperationFilter<DevTrack.Api.Swagger.SwaggerAuth>();
    });

    builder.Services.AddDbContext<DevTrackDbContext>(options =>
    {
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Configure ConnectionStrings:DefaultConnection for the local SQLite/Turso-compatible database.");
        var settings = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder(connectionString);
        if (!Path.IsPathRooted(settings.DataSource) && settings.DataSource != ":memory:")
        {
            settings.DataSource = Path.Combine(builder.Environment.ContentRootPath, settings.DataSource);
        }
        options.UseSqlite(settings.ConnectionString);
    });

    // Feature Services
    builder.Services.AddFeatures();

    var app = builder.Build();
    app.UseSerilogRequestLogging();
    app.UseExceptionHandler();
    await app.Services.GetRequiredService<DevTrack.Api.Shared.Auth.TokenSetup>().InitializeAsync();
    using (var scope = app.Services.CreateScope())
    {
        await scope.ServiceProvider.GetRequiredService<DatabaseSetup>().InitializeAsync();
    }

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers().RequireAuthorization();

    app.Run();
}
catch (Exception exception) when (exception is not OperationCanceledException)
{
    Log.Fatal(exception, "Main => DevTrack.Api terminated unexpectedly.");
    throw;
}
finally
{
    await Log.CloseAndFlushAsync();
}
