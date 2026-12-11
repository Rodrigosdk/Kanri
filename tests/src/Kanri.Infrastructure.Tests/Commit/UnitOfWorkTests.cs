using CommonTestUtilities.Entities;
using Kanri.Exception;
using Kanri.Exception.Exception;
using Kanri.Exception.Exception.Errors;
using Kanri.Infrastructure.DataAccess;
using Microsoft.EntityFrameworkCore;
using Shouldly;

namespace Kanri.Infrastructure.Tests.Commit;

public class UnitOfWorkTests(DatabaseFixture fixture) : IClassFixture<DatabaseFixture>
{
    [Fact(DisplayName = nameof(Deve_PersistirAlteracoes_Quando_ConfirmarUnitOfWork))]
    [Trait("Infrastructure", "UnitOfWork - Commit")]
    public async Task Deve_PersistirAlteracoes_Quando_ConfirmarUnitOfWork()
    {
        var userId = await SaveUser();
        await using var dbContext = fixture.CreateDbContext();
        var tracked = await dbContext.Users.SingleAsync(user => user.Id == userId);
        tracked.Deactivate();

        await CreateUnitOfWork(dbContext).CommitAsync();

        await using var verificationContext = fixture.CreateDbContext();
        var saved = await verificationContext.Users.IgnoreQueryFilters().SingleAsync(user => user.Id == userId);
        saved.Active.ShouldBeFalse();
    }

    [Fact(DisplayName = nameof(Deve_LancarConflitoSemSobrescrever_Quando_RegistroForAlteradoPorOutraOperacao))]
    [Trait("Infrastructure", "UnitOfWork - Concorrência")]
    public async Task Deve_LancarConflitoSemSobrescrever_Quando_RegistroForAlteradoPorOutraOperacao()
    {
        var userId = await SaveUser();
        await using var firstRequest = fixture.CreateDbContext();
        await using var secondRequest = fixture.CreateDbContext();
        var userInFirst = await firstRequest.Users.SingleAsync(user => user.Id == userId);
        var userInSecond = await secondRequest.Users.SingleAsync(user => user.Id == userId);

        userInFirst.Update("Primeira Alteração", userInFirst.Email, userInFirst.Password);
        await CreateUnitOfWork(firstRequest).CommitAsync();

        userInSecond.Update("Segunda Alteração", userInSecond.Email, userInSecond.Password);
        var exception = await Should.ThrowAsync<ConflictException>(() => CreateUnitOfWork(secondRequest).CommitAsync());

        exception.Message.ShouldBe(ResourcesMessageException.PERSISTENCE_CONCURRENCY_CONFLICT);
        await using var verificationContext = fixture.CreateDbContext();
        (await verificationContext.Users.AsNoTracking().SingleAsync(user => user.Id == userId))
            .Name.ShouldBe("Primeira Alteração");
    }

    [Fact(DisplayName = nameof(Deve_PermitirGravacoesSeguidas_Quando_UsarOMesmoContexto))]
    [Trait("Infrastructure", "UnitOfWork - Concorrência")]
    public async Task Deve_PermitirGravacoesSeguidas_Quando_UsarOMesmoContexto()
    {
        var userId = await SaveUser();
        await using var dbContext = fixture.CreateDbContext();
        var unitOfWork = CreateUnitOfWork(dbContext);
        var user = await dbContext.Users.SingleAsync(item => item.Id == userId);

        user.Update("Name Intermediário", user.Email, user.Password);
        await unitOfWork.CommitAsync();
        user.Update("Name Final", user.Email, user.Password);
        await unitOfWork.CommitAsync();

        await using var verificationContext = fixture.CreateDbContext();
        (await verificationContext.Users.AsNoTracking().SingleAsync(item => item.Id == userId))
            .Name.ShouldBe("Name Final");
    }

    [Fact(DisplayName = nameof(Deve_LancarConflito_Quando_DoisUsuariosForemCadastradosComOMesmoEmailAoMesmoTempo))]
    [Trait("Infrastructure", "UnitOfWork - Concorrência")]
    public async Task Deve_LancarConflito_Quando_DoisUsuariosForemCadastradosComOMesmoEmailAoMesmoTempo()
    {
        const string sharedEmail = "shared.email@example.com";
        await using var cleanContext = await fixture.CreateCleanDbContextAsync();
        await using var firstRequest = fixture.CreateDbContext();
        await using var secondRequest = fixture.CreateDbContext();
        firstRequest.Users.Add(UserBuilder.Build(email: sharedEmail));
        secondRequest.Users.Add(UserBuilder.Build(email: sharedEmail));

        await CreateUnitOfWork(firstRequest).CommitAsync();
        var exception =
            await Should.ThrowAsync<ConflictException>(() => CreateUnitOfWork(secondRequest).CommitAsync());

        exception.Code.ShouldBe(RequestErrors.UniqueViolation);
        await using var verificationContext = fixture.CreateDbContext();
        (await verificationContext.Users.CountAsync(user => user.Email == sharedEmail)).ShouldBe(1);
    }

    [Fact(DisplayName = nameof(Deve_LancarConflito_Quando_IndiceUnicoForViolado))]
    [Trait("Infrastructure", "UnitOfWork - Índice único")]
    public async Task Deve_LancarConflito_Quando_IndiceUnicoForViolado()
    {
        const string repeatedName = "Name Repetido";
        await using var dbContext = await fixture.CreateCleanDbContextAsync();
        await dbContext.Database.ExecuteSqlRawAsync("CREATE UNIQUE INDEX ix_test_users_name ON users (name);");
        try
        {
            dbContext.Users.Add(UserBuilder.Build(name: repeatedName));
            dbContext.Users.Add(UserBuilder.Build(name: repeatedName));

            var exception = await Should.ThrowAsync<ConflictException>(() => CreateUnitOfWork(dbContext).CommitAsync());

            exception.Code.ShouldBe(RequestErrors.UniqueViolation);
        }
        finally
        {
            await using var cleanup = fixture.CreateDbContext();
            await cleanup.Database.ExecuteSqlRawAsync("DROP INDEX ix_test_users_name;");
        }
    }

    private async Task<Guid> SaveUser()
    {
        await using var dbContext = fixture.CreateDbContext();
        var user = UserBuilder.Build();
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();
        return user.Id;
    }

    private static UnitOfWork CreateUnitOfWork(KanriDbContext dbContext) => new(dbContext);
}
