using System.Net;
using Kanri.Exception.Exception.Errors;

namespace Kanri.Exception.Exception;

public class ErrorOnValidationException(List<FieldError> fieldErrors)
    : KanriException(RequestErrors.ValidationFailed, string.Join("; ", fieldErrors.Select(error => error.Message)))
{
    public IReadOnlyList<FieldError> FieldErrors { get; } = fieldErrors;

    public ErrorOnValidationException(FieldError fieldError) : this([fieldError])
    {
    }

    public override HttpStatusCode GetStatusCode()
    {
        return HttpStatusCode.BadRequest;
    }

    public override List<string> GetErrorMessages()
    {
        return FieldErrors.Select(error => error.Message).ToList();
    }
}
