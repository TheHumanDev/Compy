using Compy.CLI.Commands;
using Microsoft.Extensions.DependencyInjection;

namespace Compy.CLI.DependencyInjection;

internal sealed class CompyCLIConfiguration(IServiceCollection services) : ICompyCLIConfiguration
{
    public ICompyCLIConfiguration WithCommand<TCommand>() where TCommand : class, ICLICommand, new()
    {
        TCommand command = new();

        string[] keys =
        [
            CommandIdentifier.Normalize(command.Name),
            .. command.Aliases.Select(CommandIdentifier.Normalize)
        ];

        HashSet<string> uniqueKeys = [with(StringComparer.Ordinal)];

        foreach (string key in keys)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                throw new InvalidOperationException("Command names and aliases cannot be empty.");
            }

            if (!uniqueKeys.Add(key))
            {
                throw new InvalidOperationException($"Duplicate command identifier \"{key}\".");
            }

            services.ThrowIfKeyedServiceExists<ICLICommand>(key);
        }

        foreach (string key in keys)
        {
            services.AddKeyedTransientStrict<ICLICommand, TCommand>(key);
        }

        return this;
    }
}
