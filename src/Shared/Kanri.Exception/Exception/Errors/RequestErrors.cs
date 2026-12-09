namespace Kanri.Exception.Exception.Errors;

public static class RequestErrors
{
    public const string ValidationFailed = "validation.failed";
    public const string RequestMalformed = "request.malformed";
    public const string ServerUnexpected = "server.unexpected";
    public const string ConcurrencyConflict = "persistence.concurrency_conflict";
}
