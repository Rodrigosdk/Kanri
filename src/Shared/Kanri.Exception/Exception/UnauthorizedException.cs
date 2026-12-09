using System.Net;

namespace Kanri.Exception.Exception;

public class UnauthorizedException(string message) : KanriException(message)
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
