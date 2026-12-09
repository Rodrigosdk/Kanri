namespace Kanri.Communication.Responses;

public class ResponseErrorJson
{
    public required string Code { get; init; }
    public required IReadOnlyList<string> Errors { get; init; }
    public required string TraceId { get; init; }
}
