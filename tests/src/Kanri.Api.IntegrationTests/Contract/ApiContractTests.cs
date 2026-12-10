using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Kanri.Api.IntegrationTests.Support;
using Shouldly;

namespace Kanri.Api.IntegrationTests.Contract;

// O contrato público é em inglês e versionado: rotas em /api/v1 e JSON em camelCase inglês
public class ApiContractTests(KanriApplicationFactory factory) : IClassFixture<KanriApplicationFactory>
{
    // Nomes que já existiram no contrato herdado do template; não podem voltar
    private static readonly string[] PortugueseNames =
    [
        "nome", "senha", "pagina", "tamanhoPagina", "itens", "totalItens", "totalPaginas", "expiraEm",
        "autenticacao", "usuarios", "perfil", "registrar", "entrar", "teste"
    ];

    [Fact(DisplayName = nameof(Deve_ExporApenasRotasVersionadas_Quando_DocumentoOpenApiForGerado))]
    [Trait("Integration", "Contrato da API")]
    public async Task Deve_ExporApenasRotasVersionadas_Quando_DocumentoOpenApiForGerado()
    {
        var document = await GetOpenApiDocument();

        var paths = document.GetProperty("paths").EnumerateObject().Select(path => path.Name).ToList();

        paths.ShouldNotBeEmpty();
        paths.ShouldAllBe(path => path.StartsWith("/api/v1/") || path.StartsWith("/health"));
        paths.SelectMany(path => path.Split('/', StringSplitOptions.RemoveEmptyEntries))
            .ShouldNotContain(segment => PortugueseNames.Contains(segment));
    }

    [Fact(DisplayName = nameof(Deve_UsarNomesEmIngles_Quando_SchemasForemGerados))]
    [Trait("Integration", "Contrato da API")]
    public async Task Deve_UsarNomesEmIngles_Quando_SchemasForemGerados()
    {
        var document = await GetOpenApiDocument();

        var properties = document.GetProperty("components").GetProperty("schemas").EnumerateObject()
            .Where(schema => schema.Value.TryGetProperty("properties", out _))
            .SelectMany(schema => schema.Value.GetProperty("properties").EnumerateObject()
                .Select(property => $"{schema.Name}.{property.Name}"))
            .ToList();

        properties.ShouldNotBeEmpty();
        properties.ShouldNotContain(property => PortugueseNames.Contains(property.Split('.', 2)[1]));
    }

    private async Task<JsonElement> GetOpenApiDocument()
    {
        using var client = factory
            .WithWebHostBuilder(builder => builder.UseSetting("Swagger:Enabled", "true"))
            .CreateClient();
        return await client.GetFromJsonAsync<JsonElement>("/openapi/v1.json");
    }
}
