using Compy.CLI.Commands;
using Microsoft.Extensions.DependencyInjection;

namespace Compy.CLI.DependencyInjection;

internal sealed class CompyCLIConfiguration(IServiceCollection services) : ICompyCLIConfiguration
{
    public ICompyCLIConfiguration WithCommand<TCommand>() where TCommand :  class, ICLICommand, new()
    {
        TCommand command = new();
        services.AddKeyedTransientStrict<ICLICommand, TCommand>(command.Name);

        return this;
    }
}
