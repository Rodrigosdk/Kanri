using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Kanri.Communication.Requests;
using Kanri.Exception;
using Kanri.Exception.Exception;
using Kanri.Exception.Exception.Errors;
using Microsoft.AspNetCore.Mvc;

namespace Kanri.Api.IntegrationTests.Support;

// Endpoints que existem só nos testes, para exercitar o pipeline de erros e de localização
// sem depender dos recursos de negócio do projeto
[ApiController]
[Route("api/v1/_test")]
[SuppressMessage("Performance", "CA1822", Justification = "Ações de controller não podem ser estáticas")]
public class TestController : ControllerBase
{
    public const string ThrowUri = "/api/v1/_test/error";
    public const string ValidationUri = "/api/v1/_test/validation";
    public const string BodyUri = "/api/v1/_test/body";

    [HttpGet("error")]
    public IActionResult Throw([FromServices] ExceptionToThrow exceptionToThrow) => throw exceptionToThrow.Exception;

    [HttpGet("validation")]
    public IActionResult Validation() => throw new ErrorOnValidationException(
    [
        new FieldError("email", UserErrors.EmailInvalid, ResourcesMessageException.USER_EMAIL_INVALID),
        new FieldError("pageSize", RequestErrors.PageSizeInvalid,
            string.Format(CultureInfo.CurrentCulture, ResourcesMessageException.PAGINATION_PAGE_SIZE_INVALID,
                RequestPaginationJson.MaxPageSize))
    ]);

    [HttpPost("body")]
    public IActionResult Body([FromBody] TestBody body) => Ok(body);
}

public sealed class ExceptionToThrow(System.Exception exception)
{
    public System.Exception Exception { get; } = exception;
}

public sealed class TestBody
{
    public int Quantity { get; set; }
}
