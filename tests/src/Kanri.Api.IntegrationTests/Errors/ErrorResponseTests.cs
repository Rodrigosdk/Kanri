using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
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
        var client = CreateClientThrowing(new DomainRuleException("Regra de negócio violada", UserErrors.NameRequired));

        var response = await client.GetAsync(TestController.ThrowUri);

        var problem = await ShouldBeProblem(response, HttpStatusCode.UnprocessableContent);
        Errors(problem).ShouldBe(["Regra de negócio violada"]);
        ShouldHaveCode(problem, UserErrors.NameRequired);
    }

    [Fact(DisplayName = nameof(Deve_RetornarTodosOsErros_Quando_ValidacaoFalharComVariasMensagens))]
    [Trait("Integration", "Erros - Formato único")]
    public async Task Deve_RetornarTodosOsErros_Quando_ValidacaoFalharComVariasMensagens()
    {
        var client = CreateClientThrowing(new ErrorOnValidationException(["Primeiro erro", "Segundo erro"]));

        var response = await client.GetAsync(TestController.ThrowUri);

        var problem = await ShouldBeProblem(response, HttpStatusCode.BadRequest);
        Errors(problem).ShouldBe(["Primeiro erro", "Segundo erro"]);
        ShouldHaveCode(problem, RequestErrors.ValidationFailed);
    }

    [Fact(DisplayName = nameof(Deve_RetornarNotFoundNoMesmoFormato_Quando_RecursoNaoExistir))]
    [Trait("Integration", "Erros - Formato único")]
    public async Task Deve_RetornarNotFoundNoMesmoFormato_Quando_RecursoNaoExistir()
    {
        var client = CreateClientThrowing(new NotFoundException("Recurso não encontrado", UserErrors.UserNotFound));

        var response = await client.GetAsync(TestController.ThrowUri);

        var problem = await ShouldBeProblem(response, HttpStatusCode.NotFound);
        Errors(problem).ShouldBe(["Recurso não encontrado"]);
        ShouldHaveCode(problem, UserErrors.UserNotFound);
    }

    [Fact(DisplayName = nameof(Deve_RetornarConflictNoMesmoFormato_Quando_HouverConflitoDeConcorrencia))]
    [Trait("Integration", "Erros - Formato único")]
    public async Task Deve_RetornarConflictNoMesmoFormato_Quando_HouverConflitoDeConcorrencia()
    {
        var client = CreateClientThrowing(new ConflictException(ResourcesMessageException.CONCURRENCY_CONFLICT, RequestErrors.ConcurrencyConflict));

        var response = await client.GetAsync(TestController.ThrowUri);

        var problem = await ShouldBeProblem(response, HttpStatusCode.Conflict);
        Errors(problem).ShouldBe([ResourcesMessageException.CONCURRENCY_CONFLICT]);
        ShouldHaveCode(problem, RequestErrors.ConcurrencyConflict);
    }

    [Fact(DisplayName = nameof(Deve_RetornarListaDeErros_Quando_CorpoDaRequisicaoForMalformado))]
    [Trait("Integration", "Erros - Formato único")]
    public async Task Deve_RetornarListaDeErros_Quando_CorpoDaRequisicaoForMalformado()
    {
        using var body = new StringContent("{ \"quantidade\": \"não é número\" ", Encoding.UTF8, "application/json");

        var response = await factory.CreateClient().PostAsync(TestController.BodyUri, body);

        var problem = await ShouldBeProblem(response, HttpStatusCode.BadRequest);
        Errors(problem).ShouldContain(error => error.Contains("quantidade"));
        ShouldHaveCode(problem, RequestErrors.RequestMalformed);
    }

    [Fact(DisplayName = nameof(Deve_RetornarProblemDetails_Quando_RotaNaoExistir))]
    [Trait("Integration", "Erros - Formato único")]
    public async Task Deve_RetornarProblemDetails_Quando_RotaNaoExistir()
    {
        var response = await factory.CreateClient().GetAsync("/api/rota-inexistente");

        // Erro gerado pelo próprio ASP.NET: corpo padrão, ainda sem "code" (CA12 da KNR-004)
        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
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
        Errors(problem).ShouldBe([ResourcesMessageException.UNKNOWN_ERROR]);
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
