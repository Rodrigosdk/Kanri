using System.Text.Json;
using System.Text.Json.Serialization;

namespace Kanri.Api.IntegrationTests;

public static class TestJson
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };
}
