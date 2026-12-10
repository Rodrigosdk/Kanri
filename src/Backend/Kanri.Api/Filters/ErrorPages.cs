using Kanri.Exception;
using Kanri.Exception.Exception.Errors;

namespace Kanri.Api.Filters;

// Erros que não passam pelos controllers (rota inexistente, método errado, permissão negada pela policy,
// exceção num middleware) saem no mesmo formato. As exceções dos controllers ficam com o ExceptionFilter.
public static class ErrorPages
{
    public static WebApplication UseErrorPages(this WebApplication app)
    {
        app.UseExceptionHandler(errorApp => errorApp.Run(context =>
            WriteAsync(context, StatusCodes.Status500InternalServerError, RequestErrors.ServerUnexpected,
                ResourcesMessageException.SERVER_UNEXPECTED)));

        // Só age em respostas de erro ainda sem corpo
        app.UseStatusCodePages(statusContext =>
        {
            var httpContext = statusContext.HttpContext;
            var statusCode = httpContext.Response.StatusCode;

            return statusCode switch
            {
                StatusCodes.Status401Unauthorized => WriteAsync(httpContext, statusCode,
                    AuthErrors.AuthUnauthenticated, ResourcesMessageException.AUTH_UNAUTHENTICATED),
                StatusCodes.Status403Forbidden => WriteAsync(httpContext, statusCode,
                    AuthErrors.AuthForbidden, ResourcesMessageException.AUTH_FORBIDDEN),
                StatusCodes.Status404NotFound => WriteAsync(httpContext, statusCode,
                    RequestErrors.RouteNotFound, ResourcesMessageException.ROUTE_NOT_FOUND),
                StatusCodes.Status405MethodNotAllowed => WriteAsync(httpContext, statusCode,
                    RequestErrors.MethodNotAllowed, ResourcesMessageException.ROUTE_METHOD_NOT_ALLOWED),
                StatusCodes.Status413PayloadTooLarge => WriteAsync(httpContext, statusCode,
                    RequestErrors.TooLarge, ResourcesMessageException.REQUEST_TOO_LARGE),
                StatusCodes.Status415UnsupportedMediaType => WriteAsync(httpContext, statusCode,
                    RequestErrors.UnsupportedMediaType, ResourcesMessageException.REQUEST_UNSUPPORTED_MEDIA_TYPE),
                _ => Task.CompletedTask
            };
        });

        return app;
    }

    private static Task WriteAsync(HttpContext httpContext, int statusCode, string code, string message)
    {
        httpContext.Response.StatusCode = statusCode;
        return httpContext.Response.WriteAsJsonAsync(ExceptionFilter.Body(httpContext, code, [message]));
    }
}
