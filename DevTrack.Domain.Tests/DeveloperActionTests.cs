using Microsoft.Extensions.Logging.Abstractions;
using DevTrack.Database.Entities;
using DevTrack.Features.TrainingManagement.Developers;
using DevTrack.Shared;

namespace DevTrack.Domain.Tests;

[Collection("SQL Server")]
public class DeveloperActionTests
{
    [Fact]
    public async Task CreateDeveloper_ShouldPersistAndReturnModel()
    {
        using var db = TestDbContextFactory.Create();
        var service = new DeveloperActions(db, NullLogger<DeveloperActions>.Instance);

        var result = await service.CreateDeveloperAsync(new DeveloperRequest
        {
            FullName = "Dev One",
            DeveloperCode = "DEV001",
            Email = "dev@local",
            IsActive = true
        });

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal("Dev One", result.Data.FullName);
        Assert.Single(db.TblDevelopers);
    }

    [Fact]
    public async Task CreateDeveloper_ShouldFailWhenNameMissing()
    {
        using var db = TestDbContextFactory.Create();
        var service = new DeveloperActions(db, NullLogger<DeveloperActions>.Instance);

        var result = await service.CreateDeveloperAsync(new DeveloperRequest { FullName = "" });

        Assert.True(result.IsFailure);
        Assert.Equal("Full name is required.", result.Message);
    }

    [Fact]
    public async Task GetDevelopers_ShouldReturnPagedAlphabeticalList()
    {
        using var db = TestDbContextFactory.Create();
        db.TblDevelopers.AddRange(
            new TblDevelopers { Id = 1, FullName = "Zed", IsActive = true },
            new TblDevelopers { Id = 2, FullName = "Alpha", IsActive = true },
            new TblDevelopers { Id = 3, FullName = "Mike", IsActive = false });
        await db.SaveChangesAsync();

        var service = new DeveloperActions(db, NullLogger<DeveloperActions>.Instance);
        var result = await service.GetDevelopersAsync(new PaginationRequest { PageNumber = 1, PageSize = 2 });

        Assert.Equal(2, result.Data.Count);
        Assert.Equal("Alpha", result.Data[0].FullName);
        Assert.Equal("Mike", result.Data[1].FullName);
    }
}
