using System.Net;

namespace Kanri.Exception.Exception;

public class UnauthorizedException(string message, string code) : KanriException(message, code)
{
    public override HttpStatusCode GetStatusCode()
    {
        return HttpStatusCode.Unauthorized;
    }

    public override List<string> GetErrorMessages()
    {
        return [Message];
    }
}
