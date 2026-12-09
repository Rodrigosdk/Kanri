using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Kanri.Domain.Repositories;
using Kanri.Domain.Repositories.Users;
using Kanri.Domain.Security.PasswordHashing;
using Kanri.Domain.Security.Tokens;
using Kanri.Exception;
using Kanri.Infrastructure.Configuration;
using Kanri.Infrastructure.DataAccess;
using Kanri.Infrastructure.DataAccess.Repositories;
using Kanri.Infrastructure.Security.PasswordHashing;
using Kanri.Infrastructure.Security.Tokens;

namespace Kanri.Infrastructure;

public static class DependencyInjectionExtension
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.TryAddSingleton(TimeProvider.System);
        AddDatabase(services, configuration);
        AddRepositories(services);
        AddSecurity(services, configuration);
    }

    private static void AddRepositories(IServiceCollection services)
    {
        services.AddScoped<IUsersWriteOnlyRepository, UsersRepository>();
        services.AddScoped<IUsersReadOnlyRepository, UsersRepository>();
        services.AddScoped<IUsersUpdateOnlyRepository, UsersRepository>();
    }
    
    private static void AddDatabase(IServiceCollection services,  IConfiguration configuration)
    {
        services.AddOptions<DatabaseOptions>()
            .Bind(configuration.GetSection(DatabaseOptions.SectionName))
            .Validate(options => !string.IsNullOrWhiteSpace(options.DbConnection),
                ResourcesMessageException.MISSING_CONNECTION_STRING)
            .ValidateOnStart();

        services.AddDbContext<KanriDbContext>((serviceProvider, config) =>
            config.UseDatabase(serviceProvider.GetRequiredService<IOptions<DatabaseOptions>>().Value.DbConnection));
        
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddHealthChecks().AddDbContextCheck<KanriDbContext>("database");
    }
    
    private static void AddSecurity(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IPasswordHashing, Argon2PasswordHasher>();

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(options => options.IsValid(), ResourcesMessageException.INVALID_JWT_CONFIGURATION)
            .ValidateOnStart();

        services.AddSingleton<IAccessTokenGenerator, JwtAccessTokenGenerator>();
    }
}
