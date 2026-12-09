using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Kanri.Infrastructure.DataAccess;

// Usada só pelas ferramentas do EF (dotnet ef migrations add / script), nunca pela API.
// Gerar migrations e scripts não conecta ao banco, então uma connection string de referência basta;
// para comandos que conectam (database update), defina ConnectionStrings__DbConnection.
internal class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<KanriDbContext>
{
    private const string ReferenceConnectionString = "Host=localhost;Port=5432;Database=Kanri";

    public KanriDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DbConnection");

        var options = new DbContextOptionsBuilder<KanriDbContext>();
        options.UseDatabase(string.IsNullOrWhiteSpace(connectionString) ? ReferenceConnectionString : connectionString);

        return new KanriDbContext(options.Options);
    }
}
