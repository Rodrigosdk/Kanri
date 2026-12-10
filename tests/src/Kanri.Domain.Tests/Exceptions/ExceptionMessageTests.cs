using System.Net;
using Kanri.Exception;
using Kanri.Exception.Exception;
using Kanri.Exception.Exception.Errors;
using Shouldly;

namespace Kanri.Domain.Tests.Exceptions;

public class ExceptionMessageTests
{
    [Fact(DisplayName = nameof(Deve_ExporErrosPorCampoEMensagens_Quando_ValidacaoTiverErrosDeCampo))]
    [Trait("Domain", "Exceções - ErrorOnValidationException")]
    public void Deve_ExporErrosPorCampoEMensagens_Quando_ValidacaoTiverErrosDeCampo()
    {
        List<FieldError> fieldErrors =
        [
            new("Email", UserErrors.EmailInvalid, ResourcesMessageException.USER_EMAIL_INVALID),
            new("Password", UserErrors.PasswordRequired, ResourcesMessageException.USER_PASSWORD_REQUIRED)
        ];

        var exception = new ErrorOnValidationException(fieldErrors);

        exception.FieldErrors.ShouldBe(fieldErrors);
        exception.GetErrorMessages().ShouldBe(
            [ResourcesMessageException.USER_EMAIL_INVALID, ResourcesMessageException.USER_PASSWORD_REQUIRED]);
        exception.Message.ShouldBe(
            $"{ResourcesMessageException.USER_EMAIL_INVALID}; {ResourcesMessageException.USER_PASSWORD_REQUIRED}");
        exception.Code.ShouldBe(RequestErrors.ValidationFailed);
        exception.GetStatusCode().ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact(DisplayName = nameof(Deve_ResolverAMensagemPeloCodigo_Quando_RecursoNaoForEncontrado))]
    [Trait("Domain", "Exceções - NotFoundException")]
    public void Deve_ResolverAMensagemPeloCodigo_Quando_RecursoNaoForEncontrado()
    {
        var exception = new NotFoundException(UserErrors.UserNotFound, ResourcesMessageException.USER_NOT_FOUND);

        exception.Message.ShouldBe(ResourcesMessageException.USER_NOT_FOUND);
        exception.Code.ShouldBe(UserErrors.UserNotFound);
        exception.GetStatusCode().ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact(DisplayName = nameof(Deve_ResolverAMensagemPeloCodigo_Quando_HouverConflito))]
    [Trait("Domain", "Exceções - ConflictException")]
    public void Deve_ResolverAMensagemPeloCodigo_Quando_HouverConflito()
    {
        var exception = new ConflictException(UserErrors.UserEmailTaken, ResourcesMessageException.USER_EMAIL_TAKEN);

        exception.Message.ShouldBe(ResourcesMessageException.USER_EMAIL_TAKEN);
        exception.GetStatusCode().ShouldBe(HttpStatusCode.Conflict);
    }

    [Fact(DisplayName = nameof(Deve_Responder422_Quando_RegraDeDominioForViolada))]
    [Trait("Domain", "Exceções - DomainRuleException")]
    public void Deve_Responder422_Quando_RegraDeDominioForViolada()
    {
        var exception = new DomainRuleException(UserErrors.EmailInvalid, ResourcesMessageException.USER_EMAIL_INVALID);

        exception.Message.ShouldBe(ResourcesMessageException.USER_EMAIL_INVALID);
        exception.GetStatusCode().ShouldBe(HttpStatusCode.UnprocessableContent);
    }

    [Fact(DisplayName = nameof(Deve_ResolverAMensagemPeloCodigo_Quando_AcessoNaoForAutorizado))]
    [Trait("Domain", "Exceções - UnauthorizedException")]
    public void Deve_ResolverAMensagemPeloCodigo_Quando_AcessoNaoForAutorizado()
    {
        var exception = new UnauthorizedException(AuthErrors.AuthInvalidCredentials, ResourcesMessageException.AUTH_INVALID_CREDENTIALS);

        exception.Message.ShouldBe(ResourcesMessageException.AUTH_INVALID_CREDENTIALS);
        exception.GetStatusCode().ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact(DisplayName = nameof(Deve_UsarCodigoDePermissaoNegada_Quando_AcessoForProibido))]
    [Trait("Domain", "Exceções - ForbiddenException")]
    public void Deve_UsarCodigoDePermissaoNegada_Quando_AcessoForProibido()
    {
        var exception = new ForbiddenException();

        exception.Code.ShouldBe(AuthErrors.AuthForbidden);
        exception.Message.ShouldBe(ResourcesMessageException.AUTH_FORBIDDEN);
        exception.GetStatusCode().ShouldBe(HttpStatusCode.Forbidden);
    }
}
