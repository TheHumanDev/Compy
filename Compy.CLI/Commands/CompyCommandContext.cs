using Microsoft.Extensions.Logging;

namespace Compy.CLI.Commands;

internal sealed class CompyCommandContext(
    ILogger logger,
    IReadOnlyDictionary<string, string> arguments,
    IReadOnlySet<string> flags,
    IReadOnlyDictionary<string, string> environmentVariables,
    string? input) : ICommandContext
{
    public IReadOnlyDictionary<string, string> Arguments { get; } = arguments;

    public IReadOnlySet<string> Flags { get; } = flags;

    public IReadOnlyDictionary<string, string> EnvironmentVariables { get; } = environmentVariables;

    public string? Input { get; } = input;

    public ILogger Logger { get; } = logger;
}
