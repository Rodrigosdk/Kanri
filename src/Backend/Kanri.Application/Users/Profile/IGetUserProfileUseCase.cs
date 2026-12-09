using Kanri.Communication.Responses;

namespace Kanri.Application.Users.Profile;

public interface IGetUserProfileUseCase
{
    public Task<ResponseUserProfileJson> ExecuteAsync(Guid userId, CancellationToken cancellationToken = default);
}
