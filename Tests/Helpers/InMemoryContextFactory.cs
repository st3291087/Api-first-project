using Entity.Models;
using Microsoft.EntityFrameworkCore;

namespace Tests.Helpers;

/// <summary>Creates a fresh EF Core in-memory database for each unit test, so tests never share data.</summary>
public static class InMemoryContextFactory
{
    public static Project_APIContext Create()
    {
        DbContextOptions<Project_APIContext> options = new DbContextOptionsBuilder<Project_APIContext>()
            .UseInMemoryDatabase($"unit-{Guid.NewGuid():N}")
            .Options;
        return new Project_APIContext(options);
    }
}
