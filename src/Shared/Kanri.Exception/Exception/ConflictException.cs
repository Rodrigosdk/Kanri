using System.Net;

namespace Kanri.Exception.Exception;

// O registro foi alterado por outra operação entre a leitura e a gravação
public class ConflictException(string code, string message) : KanriException(code, message)
{
    public override HttpStatusCode GetStatusCode()
    {
        return HttpStatusCode.Conflict;
    }

    public override List<string> GetErrorMessages()
    {
        return [Message];
    }
}
