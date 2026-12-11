using System.Runtime.CompilerServices;
using Kanri.Application.Users.Login;
using Kanri.Application.Users.Profile;
using Kanri.Application.Users.Register;
using Microsoft.Extensions.DependencyInjection;

[assembly: InternalsVisibleTo("Kanri.Application.Tests")]

namespace Kanri.Application;

public static class DependencyInjectionExtension
{
    public static void AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IRegisterUserUseCase, RegisterUserUseCase>();
        services.AddScoped<ILoginUseCase, LoginUseCase>();
        services.AddScoped<IGetUserProfileUseCase, GetUserProfileUseCase>();
    }
}
