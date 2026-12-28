using Microsoft.Extensions.Logging;

namespace Compy.CLI.Commands;

public interface ICommandInputParser
{
    public CommandInputParseResult Parse(
        ICLICommand command,
        IReadOnlyList<string> args,
        IReadOnlyDictionary<string, string> environmentVariables,
        ILogger logger);
}
