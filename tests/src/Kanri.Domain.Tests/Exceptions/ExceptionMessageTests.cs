using System.Net;
using Kanri.Exception;
using Kanri.Exception.Exception;
using Shouldly;
using Kanri.Exception.Exception.Errors;

namespace Kanri.Domain.Tests.Exceptions;

public class ExceptionMessageTests
{
    [Fact(DisplayName = nameof(Deve_ReunirTodosOsErrosNaMensagem_Quando_ValidacaoTiverVariosErros))]
    [Trait("Domain", "Exceções - ErrorOnValidationException")]
    public void Deve_ReunirTodosOsErrosNaMensagem_Quando_ValidacaoTiverVariosErros()
    {
        List<string> errors = [ResourcesMessageException.INVALID_REQUEST, ResourcesMessageException.INVALID_EMAIL];

        var exception = new ErrorOnValidationException(errors);

        exception.Message.ShouldBe(
            $"{ResourcesMessageException.INVALID_REQUEST}; {ResourcesMessageException.INVALID_EMAIL}");
        exception.GetErrorMessages().ShouldBe(errors);
        exception.Code.ShouldBe(RequestErrors.ValidationFailed);
    }

    [Fact(DisplayName = nameof(Deve_UsarOErroComoMensagem_Quando_ValidacaoTiverUmErro))]
    [Trait("Domain", "Exceções - ErrorOnValidationException")]
    public void Deve_UsarOErroComoMensagem_Quando_ValidacaoTiverUmErro()
    {
        var exception = new ErrorOnValidationException(ResourcesMessageException.INVALID_EMAIL);

        exception.Message.ShouldBe(ResourcesMessageException.INVALID_EMAIL);
        exception.GetErrorMessages().ShouldBe([ResourcesMessageException.INVALID_EMAIL]);
    }

    [Fact(DisplayName = nameof(Deve_ExporAMensagem_Quando_RecursoNaoForEncontrado))]
    [Trait("Domain", "Exceções - NotFoundException")]
    public void Deve_ExporAMensagem_Quando_RecursoNaoForEncontrado()
    {
        var exception = new NotFoundException(ResourcesMessageException.USER_NOT_FOUND, UserErrors.UserNotFound);

        exception.Message.ShouldBe(ResourcesMessageException.USER_NOT_FOUND);
        exception.Code.ShouldBe(UserErrors.UserNotFound);
    }

    [Fact(DisplayName = nameof(Deve_ExporAMensagem_Quando_HouverConflito))]
    [Trait("Domain", "Exceções - ConflictException")]
    public void Deve_ExporAMensagem_Quando_HouverConflito()
    {
        var exception = new ConflictException(ResourcesMessageException.CONCURRENCY_CONFLICT,
            RequestErrors.ConcurrencyConflict);

        exception.Message.ShouldBe(ResourcesMessageException.CONCURRENCY_CONFLICT);
        exception.Code.ShouldBe(RequestErrors.ConcurrencyConflict);
    }

    [Fact(DisplayName = nameof(Deve_ExporAMensagem_Quando_RegraDeDominioForViolada))]
    [Trait("Domain", "Exceções - DomainRuleException")]
    public void Deve_ExporAMensagem_Quando_RegraDeDominioForViolada()
    {
        var exception = new DomainRuleException(ResourcesMessageException.INVALID_EMAIL, UserErrors.EmailInvalid);

        exception.Message.ShouldBe(ResourcesMessageException.INVALID_EMAIL);
        exception.Code.ShouldBe(UserErrors.EmailInvalid);
        exception.GetStatusCode().ShouldBe(HttpStatusCode.UnprocessableContent);
    }

    [Fact(DisplayName = nameof(Deve_ExporAMensagem_Quando_AcessoNaoForAutorizado))]
    [Trait("Domain", "Exceções - UnauthorizedException")]
    public void Deve_ExporAMensagem_Quando_AcessoNaoForAutorizado()
    {
        var exception = new UnauthorizedException(ResourcesMessageException.USER_INVALID_CREDENTIALS,
            AuthErrors.AuthInvalidCredentials);

        exception.Message.ShouldBe(ResourcesMessageException.USER_INVALID_CREDENTIALS);
        exception.Code.ShouldBe(AuthErrors.AuthInvalidCredentials);
    }

    [Fact(DisplayName = nameof(Deve_UsarCodigoDePermissaoNegada_Quando_AcessoForProibido))]
    [Trait("Domain", "Exceções - ForbiddenException")]
    public void Deve_UsarCodigoDePermissaoNegada_Quando_AcessoForProibido()
    {
        var exception = new ForbiddenException(ResourcesMessageException.INVALID_REQUEST);

        exception.Code.ShouldBe(AuthErrors.AuthForbidden);
        exception.GetStatusCode().ShouldBe(HttpStatusCode.Forbidden);
    }
}
