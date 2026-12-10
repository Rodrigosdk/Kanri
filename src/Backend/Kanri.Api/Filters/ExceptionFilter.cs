using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Kanri.Api.Logging;
using Kanri.Api.Observability;
using Kanri.Communication.Responses;
using Kanri.Exception;
using Kanri.Exception.Exception;
using Kanri.Exception.Exception.Errors;

namespace Kanri.Api.Filters;

public class ExceptionFilter(ILogger<ExceptionFilter> logger) : IExceptionFilter
{
    public const int StatusClientClosedRequest = 499;

    public void OnException(ExceptionContext context)
    {
        var httpContext = context.HttpContext;

        switch (context.Exception)
        {
            case KanriException exception:
                var fieldErrors = (exception as ErrorOnValidationException)?.FieldErrors;
                var body = Body(httpContext, exception.Code, exception.GetErrorMessages(), fieldErrors);
                context.Result = Error((int)exception.GetStatusCode(), body);
                break;

            case BadHttpRequestException { StatusCode: StatusCodes.Status413PayloadTooLarge }:
                var tooLarge = Body(httpContext, RequestErrors.TooLarge, [ResourcesMessageException.REQUEST_TOO_LARGE]);
                context.Result = Error(StatusCodes.Status413PayloadTooLarge, tooLarge);
                break;

            case BadHttpRequestException badRequest:
                var malformed = Body(httpContext, RequestErrors.RequestMalformed, [ResourcesMessageException.REQUEST_MALFORMED]);
                context.Result = Error(badRequest.StatusCode, malformed);
                break;

            case OperationCanceledException when httpContext.RequestAborted.IsCancellationRequested:
                logger.RequestCancelled(httpContext.Request.Method, httpContext.Request.Path.Value);
                context.Result = new StatusCodeResult(StatusClientClosedRequest);
                break;

            default:
                // Detalhes de erros inesperados ficam só no log, nunca na resposta
                logger.UnhandledException(context.Exception, httpContext.Request.Method, httpContext.Request.Path.Value);
                var unexpected = Body(httpContext, RequestErrors.ServerUnexpected, [ResourcesMessageException.SERVER_UNEXPECTED]);
                context.Result = Error(StatusCodes.Status500InternalServerError, unexpected);
                break;
        }
    }

    // Corpo de erro da API; o nome do campo vai como aparece no JSON (camelCase)
    public static ResponseErrorJson Body(HttpContext httpContext, string code, List<string> errors,
        IReadOnlyList<FieldError>? fieldErrors = null)
    {
        return new ResponseErrorJson
        {
            Code = code,
            TraceId = CorrelationId.Get(httpContext),
            Errors = errors,
            FieldErrors = fieldErrors?
                .GroupBy(error => JsonNamingPolicy.CamelCase.ConvertName(error.Field))
                .ToDictionary(group => group.Key, group => group.Select(ToJson).ToList())
        };
    }

    private static ObjectResult Error(int statusCode, ResponseErrorJson body) => new(body) { StatusCode = statusCode };

    private static ResponseFieldErrorJson ToJson(FieldError error) => new() { Code = error.Code, Message = error.Message };
}
