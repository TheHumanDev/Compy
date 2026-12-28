using Compy.CLI.Commands;
using Compy.CLI.IO;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Compy.CLI.DependencyInjection;

public static class IServiceCollectionExtensions
{
    public static IServiceCollection AddCompyCLI(this IServiceCollection services, Action<ICompyCLIConfiguration> config)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(config);

        services.AddScoped<ICommandContext, CompyCommandContext>();
        services.TryAddSingleton<ICLIConsole, CLIConsole>();
        services.TryAddSingleton<ICommandInputParser, CommandInputParser>();
        services.AddKeyedTransient<ICLICommand, HelpCommand>("help");
        CompyCLIConfiguration configuration = new(services);
        config(configuration);

        return services;
    }

    public static IServiceCollection AddKeyedTransientStrict<TInterface, TImplementation>(this IServiceCollection services, object serviceKey) where TImplementation : class, TInterface
    where TInterface : class
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(serviceKey);

        services.ThrowIfKeyedServiceExists<TInterface>(serviceKey);
        return services.AddKeyedTransient<TInterface, TImplementation>(serviceKey);
    }

    public static void ThrowIfKeyedServiceExists<TService>(this IServiceCollection services, object serviceKey) where TService : class
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(serviceKey);

        bool exists = services.Any(d =>
            d.IsKeyedService &&
            d.ServiceType == typeof(TService) &&
            Equals(d.ServiceKey, serviceKey));

        if (exists)
        {
            throw new InvalidOperationException($"A keyed service of type \"{typeof(TService).FullName}\" with key \"{serviceKey}\" is already registered.");
        }
    }
}
