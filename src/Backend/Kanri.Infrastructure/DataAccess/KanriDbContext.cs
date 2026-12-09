using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Kanri.Domain.Entities;
using Kanri.Infrastructure.DataAccess.Mappings;

[assembly: InternalsVisibleTo("Kanri.Infrastructure.Tests")]
[assembly: InternalsVisibleTo("Kanri.Api.IntegrationTests")]

namespace Kanri.Infrastructure.DataAccess;

internal class KanriDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UserMap());
    }
}
