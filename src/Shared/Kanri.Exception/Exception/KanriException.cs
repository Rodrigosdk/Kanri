using System.Net;

namespace Kanri.Exception.Exception;

public abstract class KanriException(string message) : System.Exception(message)
{
    public abstract HttpStatusCode GetStatusCode();
    public abstract List<string> GetErrorMessages();
}
