using System.Net;
using Kanri.Exception.Exception.Errors;

namespace Kanri.Exception.Exception;

// O usuário está autenticado, mas não tem permissão para a operação
public class ForbiddenException(string message) : KanriException(message, AuthErrors.AuthForbidden)
{
    public override HttpStatusCode GetStatusCode()
    {
        return HttpStatusCode.Forbidden;
    }

    public override List<string> GetErrorMessages()
    {
        return [Message];
    }
}
