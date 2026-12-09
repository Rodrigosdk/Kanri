using System.Net;

namespace Kanri.Exception.Exception;

public abstract class KanriException(string message, string code) : System.Exception(message)
{
    public string Code { get; } = code;
    public abstract HttpStatusCode GetStatusCode();
    public abstract List<string> GetErrorMessages();
    
}
