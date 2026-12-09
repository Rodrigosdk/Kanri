using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Kanri.Api.Observability;
using Kanri.Communication.Responses;
using Kanri.Exception.Exception.Errors;
using Kanri.Exception;
using Kanri.Infrastructure.Configuration;

namespace Kanri.Api.Security;

public static class AuthenticationSetup
{
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>, TimeProvider>((options, jwtOptions, timeProvider) =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = jwtOptions.Value.Issuer,
                    ValidAudience = jwtOptions.Value.Audience,
                    IssuerSigningKey = jwtOptions.Value.CreateSigningKey(),
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    LifetimeValidator = (notBefore, expires, _, parameters) =>
                        IsWithinLifetime(notBefore, expires, parameters.ClockSkew, timeProvider.GetUtcNow().UtcDateTime)
                };
                options.TimeProvider = timeProvider;
                options.Events = new JwtBearerEvents { OnChallenge = WriteUnauthorizedProblemAsync };
            });

        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        return services;
    }

    private static bool IsWithinLifetime(DateTime? notBefore, DateTime? expires, TimeSpan clockSkew, DateTime utcNow) =>
        expires is not null &&
        expires.Value >= utcNow - clockSkew &&
        (notBefore is null || notBefore.Value <= utcNow + clockSkew);

    private static async Task WriteUnauthorizedProblemAsync(JwtBearerChallengeContext context)
    {
        context.HandleResponse();

        var httpContext = context.HttpContext;
        httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
        httpContext.Response.Headers.WWWAuthenticate = JwtBearerDefaults.AuthenticationScheme;

        var body = new ResponseErrorJson
        {
            Code = AuthErrors.AuthUnauthenticated,
            Errors = [ResourcesMessageException.AUTHENTICATION_REQUIRED],
            TraceId = CorrelationId.Get(httpContext)
        };

        await httpContext.Response.WriteAsJsonAsync(body);
    }
}
