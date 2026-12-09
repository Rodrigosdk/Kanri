using Kanri.Domain.Entities;

namespace Kanri.Domain.Repositories.Users;

public interface IUsersUpdateOnlyRepository
{
    Task<User?> GetByIdForUpdateAsync(Guid id, CancellationToken cancellationToken = default);
    Task<User?> GetByIdIncludingInactiveAsync(Guid id, CancellationToken cancellationToken = default);
}
