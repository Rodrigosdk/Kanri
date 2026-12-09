using System.Net;

namespace Kanri.Exception.Exception;

public class NotFoundException(string message, string code) : KanriException(message, code)
{
    public override HttpStatusCode GetStatusCode()
    {
        return HttpStatusCode.NotFound;
    }

    public override List<string> GetErrorMessages()
    {
        return [Message];
    }
}
