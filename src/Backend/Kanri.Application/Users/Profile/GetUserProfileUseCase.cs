using Kanri.Communication.Responses;
using Kanri.Domain.Repositories.Users;
using Kanri.Exception;
using Kanri.Exception.Exception;
using Kanri.Exception.Exception.Errors;

namespace Kanri.Application.Users.Profile;

internal class GetUserProfileUseCase(IUsersReadOnlyRepository usersReadOnlyRepository) : IGetUserProfileUseCase
{
    public async Task<ResponseUserProfileJson> ExecuteAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await usersReadOnlyRepository.GetByIdAsync(userId, cancellationToken)
                   ?? throw new NotFoundException(UserErrors.UserNotFound, ResourcesMessageException.USER_NOT_FOUND);

        return new ResponseUserProfileJson { Name = user.Name, Email = user.Email };
    }
}
