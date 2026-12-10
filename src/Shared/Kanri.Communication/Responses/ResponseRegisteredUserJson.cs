namespace Kanri.Communication.Responses;

public class ResponseRegisteredUserJson
{
    public string Name { get; set; } = string.Empty;

    public ResponseTokenJson Tokens { get; set; } = new();
}
