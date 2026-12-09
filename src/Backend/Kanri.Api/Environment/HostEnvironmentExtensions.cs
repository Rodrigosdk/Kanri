using System.Reflection;

namespace Kanri.Api.Environment;

public static class HostEnvironmentExtensions
{
    public static string GetApplicationVersion(this IHostEnvironment env)
    {
        var assembly = Assembly.Load(new AssemblyName(env.ApplicationName));

        return assembly
                   .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
                   .InformationalVersion?
                   .Split('+')[0]
               ?? assembly.GetName().Version?.ToString()
               ?? "1.0.0";
    }
}
