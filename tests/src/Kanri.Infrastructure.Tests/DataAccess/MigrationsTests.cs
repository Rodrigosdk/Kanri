using CommonTestUtilities.Database;
using CommonTestUtilities.Entities;
using Kanri.Infrastructure.DataAccess;
using Microsoft.EntityFrameworkCore;
using Shouldly;

namespace Kanri.Infrastructure.Tests.DataAccess;

public class MigrationsTests(DatabaseFixture fixture) : IClassFixture<DatabaseFixture>
{
    [Fact(DisplayName = nameof(Deve_NaoTerAlteracoesPendentes_Quando_ModeloForComparadoComAsMigrations))]
    [Trait("Infrastructure", "Migrations")]
    public void Deve_NaoTerAlteracoesPendentes_Quando_ModeloForComparadoComAsMigrations()
    {
        using var dbContext = fixture.CreateDbContext();

        dbContext.Database.HasPendingModelChanges().ShouldBeFalse(
            "O modelo mudou sem migration. Crie uma com: dotnet ef migrations add <Nome> " +
            "--project src/Backend/Kanri.Infrastructure --output-dir DataAccess/Migrations");
    }

    [Fact(DisplayName = nameof(Deve_AplicarTodasAsMigrations_Quando_BancoEstiverVazio))]
    [Trait("Infrastructure", "Migrations")]
    public async Task Deve_AplicarTodasAsMigrations_Quando_BancoEstiverVazio()
    {
        await TestDatabase.StartServerAsync();
        var emptyDatabase = new TestDatabase("kanri_empty");
        var options = new DbContextOptionsBuilder<KanriDbContext>().UseDatabase(emptyDatabase.ConnectionString).Options;
        await using var dbContext = new KanriDbContext(options);

        await dbContext.Database.MigrateAsync();

        var applied = await dbContext.Database.GetAppliedMigrationsAsync();
        applied.ShouldBe(dbContext.Database.GetMigrations());
    }

    [Fact(DisplayName = nameof(Deve_RecusarGravacao_Quando_DataNaoEstiverEmUtc))]
    [Trait("Infrastructure", "Migrations")]
    public async Task Deve_RecusarGravacao_Quando_DataNaoEstiverEmUtc()
    {
        // Documenta a proteção do C21: o Npgsql não grava DateTime com Kind = Local em timestamptz.
        await using var dbContext = await fixture.CreateCleanDbContextAsync();
        var user = UserBuilder.Build();
        dbContext.Users?.Add(user);
        dbContext.Entry(user).Property(u => u.CreatedAt).CurrentValue = DateTime.Now;

        var exception = await Should.ThrowAsync<System.Exception>(() => dbContext.SaveChangesAsync());

        (exception.InnerException ?? exception).Message.ShouldContain("Kind=Local");
    }
}
