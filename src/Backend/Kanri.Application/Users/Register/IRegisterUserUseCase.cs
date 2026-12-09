using Kanri.Communication.Requests;
using Kanri.Communication.Responses;

namespace Kanri.Application.Users.Register;

public interface IRegisterUserUseCase
{
    public Task<ResponseRegisteredUserJson> ExecuteAsync(RequestUserJson request,
        CancellationToken cancellationToken = default);
}
