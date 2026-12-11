using CommonTestUtilities.Database;
using Kanri.Infrastructure.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace Kanri.Infrastructure.Tests;

public sealed class DatabaseFixture : IAsyncLifetime
{
    private const string CleanTablesSql = "TRUNCATE TABLE users CASCADE;";

    private readonly TestDatabase _database = new("kanri_infrastructure_tests");

    public async Task InitializeAsync()
    {
        await TestDatabase.StartServerAsync();
        await using var dbContext = CreateDbContext();
        await dbContext.Database.MigrateAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    internal KanriDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<KanriDbContext>();
        options.UseDatabase(_database.ConnectionString);

        return new KanriDbContext(options.Options);
    }

    internal async Task<KanriDbContext> CreateCleanDbContextAsync()
    {
        var dbContext = CreateDbContext();
        await dbContext.Database.ExecuteSqlRawAsync(CleanTablesSql);

        return dbContext;
    }
}
