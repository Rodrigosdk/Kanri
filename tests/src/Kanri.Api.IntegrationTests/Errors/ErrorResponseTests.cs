using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Kanri.Api.IntegrationTests.Support;
using Kanri.Exception;
using Kanri.Exception.Exception;
using Shouldly;
using Kanri.Exception.Exception.Errors;
using System.Net.Mime;

namespace Kanri.Api.IntegrationTests.Errors;

public class ErrorResponseTests(KanriApplicationFactory factory) : IClassFixture<KanriApplicationFactory>
{
    [Fact(DisplayName = nameof(Deve_RetornarProblemDetailsComMensagem_Quando_RegraDeDominioForViolada))]
    [Trait("Integration", "Erros - Formato único")]
    public async Task Deve_RetornarProblemDetailsComMensagem_Quando_RegraDeDominioForViolada()
    {
        var client = CreateClientThrowing(new DomainRuleException(UserErrors.NameRequired, ResourcesMessageException.USER_NAME_REQUIRED));

        var response = await client.GetAsync(TestController.ThrowUri);

        var problem = await ShouldBeProblem(response, HttpStatusCode.UnprocessableContent);
        Errors(problem).ShouldBe([ResourcesMessageException.USER_NAME_REQUIRED]);
        ShouldHaveCode(problem, UserErrors.NameRequired);
    }

    [Fact(DisplayName = nameof(Deve_RetornarTodosOsErros_Quando_ValidacaoFalharComVariasMensagens))]
    [Trait("Integration", "Erros - Formato único")]
    public async Task Deve_RetornarTodosOsErros_Quando_ValidacaoFalharComVariasMensagens()
    {
        var client = CreateClientThrowing(new ErrorOnValidationException(
            [new FieldError("email", UserErrors.EmailInvalid, ResourcesMessageException.USER_EMAIL_INVALID), new FieldError("password", UserErrors.PasswordRequired, ResourcesMessageException.USER_PASSWORD_REQUIRED)]));

        var response = await client.GetAsync(TestController.ThrowUri);

        var problem = await ShouldBeProblem(response, HttpStatusCode.BadRequest);
        Errors(problem).ShouldBe(
            [ResourcesMessageException.USER_EMAIL_INVALID, ResourcesMessageException.USER_PASSWORD_REQUIRED]);
        ShouldHaveCode(problem, RequestErrors.ValidationFailed);
    }

    [Fact(DisplayName = nameof(Deve_RetornarNotFoundNoMesmoFormato_Quando_RecursoNaoExistir))]
    [Trait("Integration", "Erros - Formato único")]
    public async Task Deve_RetornarNotFoundNoMesmoFormato_Quando_RecursoNaoExistir()
    {
        var client = CreateClientThrowing(new NotFoundException(UserErrors.UserNotFound, ResourcesMessageException.USER_NOT_FOUND));

        var response = await client.GetAsync(TestController.ThrowUri);

        var problem = await ShouldBeProblem(response, HttpStatusCode.NotFound);
        Errors(problem).ShouldBe([ResourcesMessageException.USER_NOT_FOUND]);
        ShouldHaveCode(problem, UserErrors.UserNotFound);
    }

    [Fact(DisplayName = nameof(Deve_RetornarConflictNoMesmoFormato_Quando_HouverConflitoDeConcorrencia))]
    [Trait("Integration", "Erros - Formato único")]
    public async Task Deve_RetornarConflictNoMesmoFormato_Quando_HouverConflitoDeConcorrencia()
    {
        var client = CreateClientThrowing(new ConflictException(RequestErrors.ConcurrencyConflict, ResourcesMessageException.PERSISTENCE_CONCURRENCY_CONFLICT));

        var response = await client.GetAsync(TestController.ThrowUri);

        var problem = await ShouldBeProblem(response, HttpStatusCode.Conflict);
        Errors(problem).ShouldBe([ResourcesMessageException.PERSISTENCE_CONCURRENCY_CONFLICT]);
        ShouldHaveCode(problem, RequestErrors.ConcurrencyConflict);
    }

    [Theory(DisplayName = nameof(Deve_RetornarRequisicaoMalformada_Quando_CorpoNaoPuderSerLido))]
    [Trait("Integration", "Erros - Corpo inválido")]
    [InlineData("{ \"quantity\": }")]
    [InlineData("{ \"quantity\": 1, \"emial\": \"x\" }")]
    [InlineData("{ \"quantity\": \"não é número\" }")]
    [InlineData("[1, 2]")]
    [InlineData("")]
    public async Task Deve_RetornarRequisicaoMalformada_Quando_CorpoNaoPuderSerLido(string json)
    {
        var response = await PostBody(json);

        var problem = await ShouldBeProblem(response, HttpStatusCode.BadRequest);
        ShouldHaveCode(problem, RequestErrors.RequestMalformed);
        Errors(problem).ShouldBe([ResourcesMessageException.REQUEST_MALFORMED]);
        problem.TryGetProperty("fieldErrors", out _).ShouldBeFalse();
        problem.GetRawText().ShouldNotContain("Kanri.");
    }

    [Fact(DisplayName = nameof(Deve_RetornarRotaNaoEncontrada_Quando_RotaNaoExistir))]
    [Trait("Integration", "Erros - Fora dos controllers")]
    public async Task Deve_RetornarRotaNaoEncontrada_Quando_RotaNaoExistir()
    {
        var response = await factory.CreateClient().GetAsync("/api/v1/nao-existe");

        var problem = await ShouldBeProblem(response, HttpStatusCode.NotFound);
        ShouldHaveCode(problem, RequestErrors.RouteNotFound);
        Errors(problem).ShouldBe([ResourcesMessageException.ROUTE_NOT_FOUND]);
    }

    [Fact(DisplayName = nameof(Deve_RetornarMetodoNaoPermitido_Quando_RotaNaoAceitarOMetodo))]
    [Trait("Integration", "Erros - Fora dos controllers")]
    public async Task Deve_RetornarMetodoNaoPermitido_Quando_RotaNaoAceitarOMetodo()
    {
        var response = await factory.CreateClient().DeleteAsync(TestController.BodyUri);

        var problem = await ShouldBeProblem(response, HttpStatusCode.MethodNotAllowed);
        ShouldHaveCode(problem, RequestErrors.MethodNotAllowed);
    }

    [Fact(DisplayName = nameof(Deve_RetornarTipoNaoSuportado_Quando_CorpoNaoForJson))]
    [Trait("Integration", "Erros - Fora dos controllers")]
    public async Task Deve_RetornarTipoNaoSuportado_Quando_CorpoNaoForJson()
    {
        using var body = new StringContent("quantity=1", Encoding.UTF8, "text/plain");

        var response = await factory.CreateClient().PostAsync(TestController.BodyUri, body);

        var problem = await ShouldBeProblem(response, HttpStatusCode.UnsupportedMediaType);
        ShouldHaveCode(problem, RequestErrors.UnsupportedMediaType);
    }

    [Fact(DisplayName = nameof(Deve_RetornarRequisicaoGrandeDemais_Quando_CorpoPassarDoLimite))]
    [Trait("Integration", "Erros - Corpo inválido")]
    public async Task Deve_RetornarRequisicaoGrandeDemais_Quando_CorpoPassarDoLimite()
    {
        // O TestServer não aplica o limite do Kestrel: simula a exceção que ele lança ao passar de 64 KB
        var client = CreateClientThrowing(
            new BadHttpRequestException("Request body too large.", StatusCodes.Status413PayloadTooLarge));

        var response = await client.GetAsync(TestController.ThrowUri);

        var problem = await ShouldBeProblem(response, HttpStatusCode.RequestEntityTooLarge);
        ShouldHaveCode(problem, RequestErrors.TooLarge);
    }

    [Fact(DisplayName = nameof(Deve_RegistrarLogDeErroSemExporDetalhes_Quando_OcorrerErroInesperado))]
    [Trait("Integration", "Erros - Log de 500")]
    public async Task Deve_RegistrarLogDeErroSemExporDetalhes_Quando_OcorrerErroInesperado()
    {
        const string internalDetail = "detalhe interno que não pode vazar";
        var app = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
        {
            services.AddFakeLogging();
            services.AddSingleton(new ExceptionToThrow(new InvalidOperationException(internalDetail)));
        }));

        var response = await app.CreateClient().GetAsync(TestController.ThrowUri);

        var problem = await ShouldBeProblem(response, HttpStatusCode.InternalServerError);
        Errors(problem).ShouldBe([ResourcesMessageException.SERVER_UNEXPECTED]);
        problem.GetRawText().ShouldNotContain(internalDetail);
        ShouldHaveCode(problem, RequestErrors.ServerUnexpected);

        var errorLog = app.Services.GetFakeLogCollector().GetSnapshot()
            .Single(record => record.Level == LogLevel.Error && record.Category == "Kanri.Api.Filters.ExceptionFilter");
        errorLog.Exception.ShouldBeOfType<InvalidOperationException>().Message.ShouldBe(internalDetail);
        errorLog.Id.Id.ShouldBe(9001);
    }

    // Garante o formato: content type, status, lista "errors" e traceId igual ao cabeçalho de correlação
    private static async Task<JsonElement> ShouldBeProblem(HttpResponseMessage response, HttpStatusCode expectedStatus)
    {
        response.StatusCode.ShouldBe(expectedStatus);
        response.Content.Headers.ContentType?.MediaType.ShouldBe(MediaTypeNames.Application.Json);

        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        problem.EnumerateObject().Count(property => property.Name == "errors").ShouldBe(1);
        problem.GetProperty("errors").ValueKind.ShouldBe(JsonValueKind.Array);
        foreach (var unused in new[] { "status", "type", "title", "instance" })
            problem.TryGetProperty(unused, out _).ShouldBeFalse(unused);

        var traceId = problem.GetProperty("traceId").GetString();
        traceId.ShouldNotBeNullOrWhiteSpace();
        response.Headers.GetValues("X-Trace-Id").Single().ShouldBe(traceId);

        return problem;
    }

    private async Task<HttpResponseMessage> PostBody(string json)
    {
        using var body = new StringContent(json, Encoding.UTF8, "application/json");
        return await factory.CreateClient().PostAsync(TestController.BodyUri, body);
    }

    private static void ShouldHaveCode(JsonElement problem, string code)
    {
        problem.GetProperty("code").GetString().ShouldBe(code);
    }

    private static List<string> Errors(JsonElement problem) =>
        problem.GetProperty("errors").EnumerateArray().Select(error => error.GetString()!)
            .ToList();

    private HttpClient CreateClientThrowing(System.Exception exception) =>
        factory
            .WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
                services.AddSingleton(new ExceptionToThrow(exception))))
            .CreateClient();
}
