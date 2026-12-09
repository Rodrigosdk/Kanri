namespace Kanri.Domain.Security.Tokens;

public sealed record AccessToken(string Token, DateTime ExpiresAt);
