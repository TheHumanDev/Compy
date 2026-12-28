using Compy.CLI.Commands;
using Microsoft.Extensions.DependencyInjection;

namespace Compy.CLI.DependencyInjection;

public static class IServiceCollectionExtensions
{
    public static IServiceCollection AddCompyCLI(this IServiceCollection services, Action<ICompyCLIConfiguration> config)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(config);

        services.AddScoped<ICommandContext, CompyCommandContext>();
        services.AddKeyedTransient<ICLICommand, HelpCommand>("help");
        CompyCLIConfiguration configuration = new(services);
        config(configuration);

        return services;
    }

    public static IServiceCollection AddKeyedTransientStrict<TInterface, TImplementation>(this IServiceCollection services, object serviceKey) where TImplementation : class, TInterface, new()
    where TInterface : class
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(serviceKey);

        services.ThrowIfKeyedServiceExists<TInterface, TImplementation>(serviceKey);
        return services.AddKeyedTransient<TInterface, TImplementation>(serviceKey);
    }

    public static void ThrowIfKeyedServiceExists<TInterface, TImplementation>(this IServiceCollection services, object serviceKey) where TImplementation : TInterface, new()
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(serviceKey);

        bool exists = services.Any(d =>
            d.IsKeyedService &&
            d.ServiceType == typeof(TImplementation) &&
            d.ImplementationType == typeof(TInterface) &&
            Equals(d.ServiceKey, serviceKey));

        if (exists)
        {
            throw new InvalidOperationException($"A keyed service of type \"{typeof(TImplementation).FullName}\" with key \"{serviceKey}\" is already registered.");
        }
    }
}
