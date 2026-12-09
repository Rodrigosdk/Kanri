using System.Globalization;
using Kanri.Domain.SeedWorks;
using Shouldly;

namespace Kanri.Domain.Tests.SeedWorks;

public class EntityTests
{
    [Fact(DisplayName = nameof(Deve_GerarIdVersao7_Quando_EntidadeForCriada))]
    [Trait("Domain", "Entity - Id")]
    public void Deve_GerarIdVersao7_Quando_EntidadeForCriada()
    {
        var entity = new FakeEntity();

        entity.Id.ShouldNotBe(Guid.Empty);
        entity.Id.Version.ShouldBe(7);
    }

    [Fact(DisplayName = nameof(Deve_GravarOMomentoDaCriacaoNoId_Quando_EntidadeForCriada))]
    [Trait("Domain", "Entity - Id")]
    public void Deve_GravarOMomentoDaCriacaoNoId_Quando_EntidadeForCriada()
    {
        var beforeCreation = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        var entity = new FakeEntity();

        var afterCreation = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        TimestampOf(entity.Id).ShouldBeInRange(beforeCreation, afterCreation);
    }

    [Fact(DisplayName = nameof(Deve_OrdenarIdsPeloMomentoDaCriacao_Quando_EntidadesForemCriadasEmMilissegundosDiferentes))]
    [Trait("Domain", "Entity - Id")]
    public void Deve_OrdenarIdsPeloMomentoDaCriacao_Quando_EntidadesForemCriadasEmMilissegundosDiferentes()
    {
        var first = new FakeEntity();
        WaitForNextMillisecond(TimestampOf(first.Id));

        var second = new FakeEntity();

        // O PostgreSQL ordena uuid byte a byte, que é a mesma ordem do texto em hexadecimal.
        string.CompareOrdinal(second.Id.ToString(), first.Id.ToString()).ShouldBeGreaterThan(0);
    }

    [Fact(DisplayName = nameof(Deve_GerarIdsDiferentes_Quando_VariasEntidadesForemCriadasEmSequencia))]
    [Trait("Domain", "Entity - Id")]
    public void Deve_GerarIdsDiferentes_Quando_VariasEntidadesForemCriadasEmSequencia()
    {
        var ids = Enumerable.Range(0, 1_000).Select(_ => new FakeEntity().Id).ToList();

        ids.Distinct().Count().ShouldBe(ids.Count);
    }

    // Os 48 primeiros bits de um UUID v7 são o Unix time em milissegundos (RFC 9562).
    private static long TimestampOf(Guid id) =>
        long.Parse(id.ToString("N")[..12], NumberStyles.HexNumber, CultureInfo.InvariantCulture);

    private static void WaitForNextMillisecond(long millisecond)
    {
        while (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() <= millisecond)
            Thread.Sleep(1);
    }

    private sealed class FakeEntity : Entity;
}
