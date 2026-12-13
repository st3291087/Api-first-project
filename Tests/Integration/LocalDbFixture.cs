using Entity.Models;
using Microsoft.EntityFrameworkCore;

namespace Tests.Integration;

/// <summary>
/// Creates a temporary SQL Server LocalDB database with the real schema for one test class, and deletes it afterwards.
/// The school database is never used.
/// </summary>
public sealed class LocalDbFixture : IAsyncLifetime
{
    private readonly string _connectionString =
        $@"Server=(localdb)\MSSQLLocalDB;Database=MyStoreTests_{Guid.NewGuid():N};Trusted_Connection=True;TrustServerCertificate=True";

    public Project_APIContext CreateContext()
    {
        DbContextOptions<Project_APIContext> options = new DbContextOptionsBuilder<Project_APIContext>()
            .UseSqlServer(_connectionString)
            .Options;
        return new Project_APIContext(options);
    }

    public async Task InitializeAsync()
    {
        await using Project_APIContext context = CreateContext();
        await context.Database.EnsureCreatedAsync();
    }

    public async Task DisposeAsync()
    {
        await using Project_APIContext context = CreateContext();
        await context.Database.EnsureDeletedAsync();
    }
}
