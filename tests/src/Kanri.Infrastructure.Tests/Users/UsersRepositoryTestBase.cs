using Kanri.Infrastructure.DataAccess;
using Kanri.Infrastructure.DataAccess.Repositories;

namespace Kanri.Infrastructure.Tests.Users;

public abstract class UsersRepositoryTestBase(DatabaseFixture fixture)
    : IClassFixture<DatabaseFixture>
{
    protected DatabaseFixture Fixture { get; } = fixture;

    internal static UsersRepository CreateRepository(KanriDbContext dbContext) => new(dbContext);
}
