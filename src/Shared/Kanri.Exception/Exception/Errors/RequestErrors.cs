namespace Kanri.Exception.Exception.Errors;

public static class RequestErrors
{
    public const string ValidationFailed = "validation.failed";
    public const string RequestMalformed = "request.malformed";
    public const string UnsupportedMediaType = "request.unsupported_media_type";
    public const string TooLarge = "request.too_large";
    public const string RouteNotFound = "route.not_found";
    public const string MethodNotAllowed = "route.method_not_allowed";
    public const string ServerUnexpected = "server.unexpected";
    public const string ConcurrencyConflict = "persistence.concurrency_conflict";
    public const string UniqueViolation = "persistence.unique_violation";
    public const string PageInvalid = "pagination.page.invalid";
    public const string PageSizeInvalid = "pagination.page_size.invalid";
}
