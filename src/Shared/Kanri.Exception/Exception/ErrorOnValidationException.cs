using System.Net;
using Kanri.Exception.Exception.Errors;

namespace Kanri.Exception.Exception;

public class ErrorOnValidationException(List<string> errors) : KanriException(string.Join("; ", errors), RequestErrors.ValidationFailed)
{
    public ErrorOnValidationException(string error) : this([error])
    {
    }

    public override HttpStatusCode GetStatusCode()
    {
        return HttpStatusCode.BadRequest;
    }

    public override List<string> GetErrorMessages()
    {
        return errors;
    }
}
