using System.Net;

namespace Kanri.Exception.Exception;

public class UnauthorizedException(string code, string message) : KanriException(code, message)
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
