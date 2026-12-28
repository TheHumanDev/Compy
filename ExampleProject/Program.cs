using System.Text;
using Compy.CLI.Commands;
using Compy.CLI.DependencyInjection;
using Compy.CLI.IO;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace ExampleProject;

internal static class Program
{
    private static async Task<int> Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        ServiceCollection services = new();
        services.AddCompyCLI(static config => { });
        services.AddSingleton<ILogger>(NullLogger.Instance);
        ServiceProvider provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });

        CommandHost host = ActivatorUtilities.CreateInstance<CommandHost>(provider, provider);

#pragma warning disable CA2007 // Consider calling ConfigureAwait on the awaited task
        return await host.Launch(args);
#pragma warning restore CA2007 // Consider calling ConfigureAwait on the awaited task
    }
}
