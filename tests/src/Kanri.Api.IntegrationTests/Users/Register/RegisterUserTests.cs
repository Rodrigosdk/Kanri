using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CommonTestUtilities.Requests;
using Kanri.Communication.Requests;
using Kanri.Domain.Validations;
using Kanri.Exception;
using Kanri.Exception.Exception.Errors;
using Kanri.Infrastructure.Security.PasswordHashing;
using Microsoft.EntityFrameworkCore;
using Shouldly;

namespace Kanri.Api.IntegrationTests.Users.Register;

public class RegisterUserTests(KanriApplicationFactory factory) : UsersTestBase(factory)
{
    [Fact(DisplayName = nameof(Deve_Cadastrar_Quando_RequisicaoForValida))]
    [Trait("Integration", "Users - Cadastro")]
    public async Task Deve_Cadastrar_Quando_RequisicaoForValida()
    {
        var request = RequestUserJsonBuilder.Build();

        var response = await PostWithoutToken(RegisterUri, request);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var saved = await FindActiveByEmail(request.Email.ToLowerInvariant());
        saved.Active.ShouldBeTrue();
        saved.Name.ShouldBe(request.Name.Trim());
        saved.Email.ShouldBe(request.Email.ToLowerInvariant());
        saved.Password.ShouldNotBe(request.Password);
        new Argon2PasswordHasher().VerifyPassword(request.Password, saved.Password).ShouldBeTrue();
    }

    [Fact(DisplayName = nameof(Deve_NaoExporASenha_Quando_Cadastrar))]
    [Trait("Integration", "Users - Cadastro")]
    public async Task Deve_NaoExporASenha_Quando_Cadastrar()
    {
        var request = RequestUserJsonBuilder.Build();

        var response = await PostWithoutToken(RegisterUri, request);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var body = await response.Content.ReadAsStringAsync();
        body.ShouldNotContain(request.Password);
        body.ShouldNotContain("password", Case.Insensitive);
    }

    [Fact(DisplayName = nameof(Deve_RetornarConflictSemGravar_Quando_EmailJaEstiverEmUso))]
    [Trait("Integration", "Users - Cadastro")]
    public async Task Deve_RetornarConflictSemGravar_Quando_EmailJaEstiverEmUso()
    {
        var existing = RequestUserJsonBuilder.Build();
        (await PostWithoutToken(RegisterUri, existing)).StatusCode.ShouldBe(HttpStatusCode.Created);

        var response = await PostWithoutToken(RegisterUri, RequestUserJsonBuilder.Build(email: existing.Email));

        response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var body = await response.Content.ReadAsStringAsync();
        body.ShouldContain(ResourcesMessageException.USER_EMAIL_TAKEN);
        body.ShouldContain(UserErrors.UserEmailTaken);
        (await CountByEmail(existing.Email.ToLowerInvariant())).ShouldBe(1);
    }

    [Fact(DisplayName = nameof(Deve_CadastrarNovoUsuarioSemReativar_Quando_EmailForDeUsuarioInativo))]
    [Trait("Integration", "Users - Cadastro")]
    public async Task Deve_CadastrarNovoUsuarioSemReativar_Quando_EmailForDeUsuarioInativo()
    {
        var original = RequestUserJsonBuilder.Build();
        var inactiveUserId = await RegisterAndDeactivate(original);

        var response = await PostWithoutToken(RegisterUri,
            RequestUserJsonBuilder.Build(email: original.Email, password: original.Password));

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        var email = original.Email.ToLowerInvariant();
        var created = await FindActiveByEmail(email);
        created.Id.ShouldNotBe(inactiveUserId);
        var inactive = await FindById(inactiveUserId);
        inactive.Active.ShouldBeFalse();
        inactive.DeactivatedAt.ShouldNotBeNull();
        (await CountByEmail(email)).ShouldBe(2);
    }

    [Fact(DisplayName = nameof(Deve_RetornarBadRequestComTodosOsErros_Quando_CamposForemInvalidos))]
    [Trait("Integration", "Users - Cadastro")]
    public async Task Deve_RetornarBadRequestComTodosOsErros_Quando_CamposForemInvalidos()
    {
        var request = RequestUserJsonBuilder.Build(name: "   ", email: "invalido", password: "curta");

        var response = await PostWithoutToken(RegisterUri, request);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadAsStringAsync();
        body.ShouldContain(ResourcesMessageException.USER_NAME_REQUIRED);
        body.ShouldContain(ResourcesMessageException.USER_EMAIL_INVALID);
        body.ShouldContain(FieldLimits.UserPasswordTooShort);
        (await CountByEmail("invalido")).ShouldBe(0);
    }

    [Fact(DisplayName = nameof(Deve_RetornarErrosPorCampo_Quando_CamposForemInvalidos))]
    [Trait("Integration", "Users - Cadastro")]
    public async Task Deve_RetornarErrosPorCampo_Quando_CamposForemInvalidos()
    {
        var request = RequestUserJsonBuilder.Build(name: "   ", email: "invalido", password: "curta");

        var response = await PostWithoutToken(RegisterUri, request);

        var fieldErrors = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("fieldErrors");
        FirstCode(fieldErrors, "name").ShouldBe(UserErrors.NameRequired);
        FirstCode(fieldErrors, "email").ShouldBe(UserErrors.EmailInvalid);
        FirstCode(fieldErrors, "password").ShouldBe(UserErrors.PasswordTooShort);
        fieldErrors.GetProperty("email")[0].GetProperty("message").GetString()
            .ShouldBe(ResourcesMessageException.USER_EMAIL_INVALID);
    }

    private static string? FirstCode(JsonElement fieldErrors, string field) =>
        fieldErrors.GetProperty(field)[0].GetProperty("code").GetString();

    private async Task<Guid> RegisterAndDeactivate(RequestUserJson request)
    {
        var response = await PostWithoutToken(RegisterUri, request);
        response.StatusCode.ShouldBe(HttpStatusCode.Created);

        var email = request.Email.ToLowerInvariant();
        if (DbContext.Users == null) return Guid.Empty;
        var user = await DbContext.Users.SingleAsync(item => item.Email == email);
        user.Deactivate();
        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();

        return user.Id;

    }
}
