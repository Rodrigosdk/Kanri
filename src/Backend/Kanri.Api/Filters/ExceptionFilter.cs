using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Kanri.Api.Logging;
using Kanri.Api.Observability;
using Kanri.Communication.Responses;
using Kanri.Exception.Exception.Errors;
using Kanri.Exception.Exception;
using Kanri.Exception;

namespace Kanri.Api.Filters;

public class ExceptionFilter(ILogger<ExceptionFilter> logger)
    : IExceptionFilter
{
    public const int StatusClientClosedRequest = 499;

    public void OnException(ExceptionContext context)
    {
        switch (context.Exception)
        {
            case KanriException appException:
                SetErrorResult(context, (int)appException.GetStatusCode(), appException.Code,
                    appException.GetErrorMessages());
                break;
            case BadHttpRequestException badHttpRequestException:
                SetErrorResult(context, badHttpRequestException.StatusCode, RequestErrors.RequestMalformed,
                    [ResourcesMessageException.INVALID_REQUEST]);
                break;
            case OperationCanceledException when context.HttpContext.RequestAborted.IsCancellationRequested:
                logger.RequestCancelled(context.HttpContext.Request.Method, context.HttpContext.Request.Path.Value);
                context.Result = new StatusCodeResult(StatusClientClosedRequest);
                break;
            default:
                // Detalhes de erros inesperados ficam só no log, nunca na resposta
                logger.UnhandledException(context.Exception, context.HttpContext.Request.Method,
                    context.HttpContext.Request.Path.Value);
                SetErrorResult(context, StatusCodes.Status500InternalServerError, RequestErrors.ServerUnexpected,
                    [ResourcesMessageException.UNKNOWN_ERROR]);
                break;
        }
    }

    private static void SetErrorResult(ExceptionContext context, int statusCode, string code, List<string> errors)
    {
        var body = new ResponseErrorJson
        {
            Code = code,
            Errors = errors,
            TraceId = CorrelationId.Get(context.HttpContext)
        };

        context.Result = new ObjectResult(body) { StatusCode = statusCode };
    }
}
