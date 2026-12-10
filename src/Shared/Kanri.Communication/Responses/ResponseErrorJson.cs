using System.Text.Json.Serialization;

namespace Kanri.Communication.Responses;

public class ResponseErrorJson
{
    public required string Code { get; init; }
    public required string TraceId { get; init; }
    public required IReadOnlyList<string> Errors { get; init; }

    // Só em erro de validação: campo (nome no JSON) → erros dele
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, List<ResponseFieldErrorJson>>? FieldErrors { get; init; }
}
