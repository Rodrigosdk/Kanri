using System.Net;

namespace Kanri.Exception.Exception;

public class NotFoundException(string code, string message) : KanriException(code, message)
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
