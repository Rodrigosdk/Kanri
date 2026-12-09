using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Kanri.Infrastructure.DataAccess.Migrations;

public static class DatabaseMigration
{
    public static async Task ExecuteMigrationsAsync(IServiceProvider serviceProvider)
    {
        var dbContext = serviceProvider.GetRequiredService<KanriDbContext>();
        await dbContext.Database.MigrateAsync();
    }
}