using System.Runtime.CompilerServices;
using Kanri.Domain.Entities;
using Kanri.Infrastructure.DataAccess.Mappings;
using Microsoft.EntityFrameworkCore;

[assembly: InternalsVisibleTo("Kanri.Infrastructure.Tests")]
[assembly: InternalsVisibleTo("Kanri.Api.IntegrationTests")]

namespace Kanri.Infrastructure.DataAccess;

internal class KanriDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UserMap());
    }
}
