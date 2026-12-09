using Kanri.Communication.Requests;
using Kanri.Communication.Responses;

namespace Kanri.Application.Users.Login;

public interface ILoginUseCase
{
    public Task<ResponseLoginJson>
        ExecuteAsync(RequestLoginJson request, CancellationToken cancellationToken = default);
}
