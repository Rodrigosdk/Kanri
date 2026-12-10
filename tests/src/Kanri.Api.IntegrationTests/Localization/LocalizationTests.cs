using System.Net;
using Kanri.Api.IntegrationTests.Support;
using Shouldly;

namespace Kanri.Api.IntegrationTests.Localization;

public class LocalizationTests(KanriApplicationFactory factory) : IClassFixture<KanriApplicationFactory>
{
    [Theory(DisplayName = nameof(Deve_ResponderNoIdiomaPedido_Quando_AcceptLanguageForSuportado))]
    [Trait("Integration", "Localização")]
    [InlineData("en", "Invalid email.")]
    [InlineData("en-US", "Invalid email.")]
    [InlineData("pt-BR", "E-mail inválido.")]
    public async Task Deve_ResponderNoIdiomaPedido_Quando_AcceptLanguageForSuportado(string language,
        string expectedMessage)
    {
        var body = await SendInvalidRequest(language);

        body.ShouldContain(expectedMessage);
    }

    [Theory(DisplayName = nameof(Deve_ResponderEmPortugues_Quando_AcceptLanguageNaoForSuportadoOuAusente))]
    [Trait("Integration", "Localização")]
    [InlineData(null)]
    [InlineData("fr")]
    public async Task Deve_ResponderEmPortugues_Quando_AcceptLanguageNaoForSuportadoOuAusente(string? language)
    {
        var body = await SendInvalidRequest(language);

        body.ShouldContain("E-mail inválido.");
    }

    [Fact(DisplayName = nameof(Deve_FormatarMensagemComLimiteEmIngles_Quando_AcceptLanguageForIngles))]
    [Trait("Integration", "Localização")]
    public async Task Deve_FormatarMensagemComLimiteEmIngles_Quando_AcceptLanguageForIngles()
    {
        var body = await SendInvalidRequest("en");

        body.ShouldContain("The page size must be between 1 and 100.");
    }

    [Theory(DisplayName = nameof(Deve_InformarOIdiomaDaResposta_Quando_HouverErro))]
    [Trait("Integration", "Localização")]
    [InlineData("en-US", "en")]
    [InlineData("fr", "pt-BR")]
    [InlineData(null, "pt-BR")]
    public async Task Deve_InformarOIdiomaDaResposta_Quando_HouverErro(string? language, string expectedLanguage)
    {
        using var client = CreateClient(language);

        var response = await client.GetAsync(TestController.ValidationUri);

        response.Content.Headers.ContentLanguage.ShouldBe([expectedLanguage]);
    }

    [Fact(DisplayName = nameof(Deve_TraduzirErroForaDosControllers_Quando_AcceptLanguageForIngles))]
    [Trait("Integration", "Localização")]
    public async Task Deve_TraduzirErroForaDosControllers_Quando_AcceptLanguageForIngles()
    {
        using var client = CreateClient("en");

        var response = await client.GetAsync("/api/v1/nao-existe");

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await response.Content.ReadAsStringAsync()).ShouldContain("Resource not found.");
    }

    private HttpClient CreateClient(string? language)
    {
        var client = factory.CreateClient();
        if (language is not null)
            client.DefaultRequestHeaders.AcceptLanguage.ParseAdd(language);

        return client;
    }

    private async Task<string> SendInvalidRequest(string? language)
    {
        using var client = CreateClient(language);

        var response = await client.GetAsync(TestController.ValidationUri);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        return await response.Content.ReadAsStringAsync();
    }
}
