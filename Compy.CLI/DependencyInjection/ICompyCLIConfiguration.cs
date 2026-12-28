using Compy.CLI.Commands;

namespace Compy.CLI.DependencyInjection;

public interface ICompyCLIConfiguration
{
    public ICompyCLIConfiguration WithCommand<TCommand>() where TCommand : class, ICLICommand, new();
}
