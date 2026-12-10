namespace Kanri.Communication.Responses;

public class ResponseLoginJson
{
    public string Name { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}
