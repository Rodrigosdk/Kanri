using System.Text.RegularExpressions;
using Kanri.Infrastructure.DataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Shouldly;

namespace Kanri.Infrastructure.Tests.DataAccess;

// Convenções do modelo que impedem a volta de C17 (tabela sem PK) e C21 (entidade × schema divergentes).
// Só lê o modelo montado pelos mapeamentos: não precisa de banco.
public partial class ModelConventionsTests
{
    private const string TimestampWithTimeZone = "timestamp with time zone";

    // Entidades sem chave permitidas: só views de leitura, sempre listadas aqui de propósito.
    private static readonly HashSet<string> KeylessAllowed = [];

    private static readonly IModel Model = CreateModel();

    [Fact(DisplayName = nameof(Deve_TerChavePrimaria_Quando_EntidadeForMapeada))]
    [Trait("Infrastructure", "Modelo - Convenções")]
    public void Deve_TerChavePrimaria_Quando_EntidadeForMapeada()
    {
        var violations = Model.GetEntityTypes()
            .Where(entity => entity.FindPrimaryKey() is null && !KeylessAllowed.Contains(entity.ClrType.Name))
            .Select(entity => entity.ClrType.Name)
            .ToList();

        violations.ShouldBeEmpty($"Entidades sem chave primária: {string.Join(", ", violations)}");
    }

    [Fact(DisplayName = nameof(Deve_MapearDatasComoTimestamptz_Quando_PropriedadeForDeData))]
    [Trait("Infrastructure", "Modelo - Convenções")]
    public void Deve_MapearDatasComoTimestamptz_Quando_PropriedadeForDeData()
    {
        var violations = AllProperties()
            .Where(p => IsType<DateTimeOffset>(p)
                        || (IsType<DateTime>(p) && p.GetColumnType() != TimestampWithTimeZone))
            .Select(Describe)
            .ToList();

        violations.ShouldBeEmpty(
            $"Datas devem ser DateTime em '{TimestampWithTimeZone}' (nunca DateTimeOffset): {string.Join(", ", violations)}");
    }

    [Fact(DisplayName = nameof(Deve_UsarSnakeCase_Quando_NomearTabelasEColunas))]
    [Trait("Infrastructure", "Modelo - Convenções")]
    public void Deve_UsarSnakeCase_Quando_NomearTabelasEColunas()
    {
        var tables = Model.GetEntityTypes()
            .Select(entity => entity.GetTableName())
            .Where(table => table is not null && !SnakeCase().IsMatch(table))
            .Select(table => $"tabela {table}");

        var columns = AllProperties()
            .Where(p => !SnakeCase().IsMatch(p.GetColumnName()))
            .Select(p => $"coluna {Describe(p)} ({p.GetColumnName()})");

        var violations = tables.Concat(columns).ToList();

        violations.ShouldBeEmpty($"Nomes fora de snake_case: {string.Join(", ", violations)}");
    }

    [Fact(DisplayName = nameof(Deve_TerTamanhoMaximoOuTextExplicito_Quando_PropriedadeForString))]
    [Trait("Infrastructure", "Modelo - Convenções")]
    public void Deve_TerTamanhoMaximoOuTextExplicito_Quando_PropriedadeForString()
    {
        // GetColumnType() devolve "text" também por padrão; por isso o teste exige o HasColumnType explícito.
        var violations = AllProperties()
            .Where(p => p.ClrType == typeof(string)
                        && p.GetMaxLength() is null
                        && p[RelationalAnnotationNames.ColumnType] as string != "text")
            .Select(Describe)
            .ToList();

        violations.ShouldBeEmpty(
            $"Strings sem HasMaxLength nem HasColumnType(\"text\"): {string.Join(", ", violations)}");
    }

    [Fact(DisplayName = nameof(Deve_SerNaoNulo_Quando_PropriedadeForBooleana))]
    [Trait("Infrastructure", "Modelo - Convenções")]
    public void Deve_SerNaoNulo_Quando_PropriedadeForBooleana()
    {
        var violations = AllProperties()
            .Where(p => IsType<bool>(p) && (p.IsNullable || p.ClrType == typeof(bool?)))
            .Select(Describe)
            .ToList();

        violations.ShouldBeEmpty($"Booleanos anuláveis: {string.Join(", ", violations)}");
    }

    private static IModel CreateModel()
    {
        // A connection string não é usada: o modelo é montado sem abrir conexão.
        var options = new DbContextOptionsBuilder<KanriDbContext>()
            .UseDatabase("Host=localhost;Database=model_only")
            .Options;

        using var dbContext = new KanriDbContext(options);
        return dbContext.GetService<IDesignTimeModel>().Model;
    }

    private static IEnumerable<IProperty> AllProperties() =>
        Model.GetEntityTypes().SelectMany(entity => entity.GetProperties());

    private static bool IsType<T>(IProperty property) where T : struct =>
        property.ClrType == typeof(T) || property.ClrType == typeof(T?);

    private static string Describe(IProperty property) =>
        $"{property.DeclaringType.ClrType.Name}.{property.Name}";

    [GeneratedRegex("^[a-z][a-z0-9_]*$")]
    private static partial Regex SnakeCase();
}
