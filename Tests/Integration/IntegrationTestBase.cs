using Entity.Models;
using Microsoft.EntityFrameworkCore.Storage;

namespace Tests.Integration;

/// <summary>
/// Gives each integration test its own context inside a transaction that is rolled back at the end,
/// so tests in the same class do not see each other's rows.
/// </summary>
public abstract class IntegrationTestBase : IClassFixture<LocalDbFixture>, IAsyncLifetime
{
    private IDbContextTransaction? _transaction;

    protected IntegrationTestBase(LocalDbFixture fixture)
    {
        Context = fixture.CreateContext();
    }

    protected Project_APIContext Context { get; }

    public async Task InitializeAsync()
    {
        _transaction = await Context.Database.BeginTransactionAsync();
    }

    public async Task DisposeAsync()
    {
        if (_transaction != null)
            await _transaction.RollbackAsync();
        await Context.DisposeAsync();
    }

    /// <summary>Saves seed data and clears the change tracker, so the code under test reads from the database.</summary>
    protected async Task SeedAsync(params object[] entities)
    {
        Context.AddRange(entities);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
}
