using Kanri.Domain.Entities;

namespace Kanri.Domain.Repositories.Users;

public interface IUsersWriteOnlyRepository
{
    Task AddAsync(User user);
}
