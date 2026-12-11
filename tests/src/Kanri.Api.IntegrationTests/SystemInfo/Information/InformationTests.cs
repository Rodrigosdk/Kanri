using System.Net;
using Kanri.Api.IntegrationTests.Users;
using Shouldly;

namespace Kanri.Api.IntegrationTests.SystemInfo.Information;

public class InformationTests(KanriApplicationFactory factory) : SystemTestBase(factory)
{
    [Fact(DisplayName = nameof(Deve_RetornarInformacoesDaApi_Quando_SenhaForChamado))]
    [Trait("Integration", "System - Information")]
    public async Task Deve_RetornarInformacoesDaApi_Quando_SenhaForChamado()
    {

        var request = await Get(InformationSystem);
        var response = await request.Content.ReadAsStringAsync();
        request.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.ShouldContain("Kanri");
        response.ShouldContain("Testing");
        response.ShouldContain("1.0.0");
    }
}
