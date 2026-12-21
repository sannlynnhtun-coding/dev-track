using DevTrack.Database.Entities;
using DevTrack.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DevTrack.Features.TrainingManagement.Developers;

public sealed class CreateDeveloperAction(DevTrackDbContext db, ILogger<CreateDeveloperAction> logger)
{
    private const int MaximumNameLength = 150;
    private const int MaximumCodeLength = 50;
    private const int MaximumEmailLength = 150;
    private const int MaximumPhoneLength = 50;

    public async Task<Result<DeveloperResponse>> ExecuteAsync(
        DeveloperRequest request,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("ExecuteAsync => CreateDeveloper started.");
        try
        {
            if (request is null || string.IsNullOrWhiteSpace(request.FullName))
            {
                logger.LogWarning("ExecuteAsync => Developer name is required.");
                return Result<DeveloperResponse>.Failure("Full name is required.");
            }

            if (request.FullName.Length > MaximumNameLength || request.DeveloperCode?.Length > MaximumCodeLength || request.Email?.Length > MaximumEmailLength || request.Phone?.Length > MaximumPhoneLength)
            {
                logger.LogWarning("ExecuteAsync => Developer input exceeds column lengths.");
                return Result<DeveloperResponse>.Failure("Developer details exceed the allowed length.");
            }

            var developer = new TblDevelopers
            {
                FullName = request.FullName,
                DeveloperCode = request.DeveloperCode,
                Email = request.Email,
                Phone = request.Phone,
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow
            };
            db.TblDevelopers.Add(developer);
            await db.SaveChangesAsync(cancellationToken);
            logger.LogInformation("ExecuteAsync => Developer created. DeveloperId={DeveloperId}", developer.Id);
            return Result<DeveloperResponse>.Success(new DeveloperResponse
            {
                Id = developer.Id,
                FullName = developer.FullName,
                DeveloperCode = developer.DeveloperCode,
                Email = developer.Email,
                IsActive = developer.IsActive ?? true
            }, "Developer created successfully.");
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "ExecuteAsync => CreateDeveloper failed.");
            return Result<DeveloperResponse>.Failure("Unable to complete the operation. Please try again.");
        }
    }
}
