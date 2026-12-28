using Microsoft.Extensions.Logging;

namespace Compy.CLI.Commands;

/// <summary>
/// Represents a context of a specific command being invoked. This contains parameters and initial state.
/// </summary>
public interface ICommandContext
{
    /// <summary>
    /// The arguments passed in. These are key-value pairs.
    /// </summary>
    public IReadOnlyDictionary<string, string> Arguments { get; }

    /// <summary>
    /// The flags passed in. These are just boolean values and do not have a parameter.
    /// </summary>
    public IReadOnlySet<string> Flags { get; }

    /// <summary>
    /// Environment variables pulled from the current running environment. Used to provide
    /// command defaults or universal behavior.
    /// </summary>
    public IReadOnlyDictionary<string, string> EnvironmentVariables { get; }

    /// <summary>
    /// The raw input. Used for commands that take in an unnamed parameter.
    /// </summary>
    public string? Input { get; }

    /// <summary>
    /// The logger used to log diagnostics during command execution.
    /// </summary>
    public ILogger Logger { get; }
}
