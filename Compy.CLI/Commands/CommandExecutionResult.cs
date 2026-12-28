using System.Diagnostics.CodeAnalysis;
using Compy.CLI.Diagnostics;

namespace Compy.CLI.Commands;

/// <summary>
/// The result of the execution of an <see cref="ICLICommand"/>.
/// </summary>
public sealed class CommandExecutionResult
{
    /// <summary>
    /// Creates a new instance of <see cref="CommandExecutionResult" />.
    /// </summary>
    private CommandExecutionResult() { }

    /// <summary>
    /// True if the command execution was successful. False otherwise.
    /// </summary>
    [MemberNotNullWhen(false, nameof(ErrorType))]
    public bool Success { get; init; }

    /// <summary>
    /// The type of the error.
    /// </summary>
    public CLIError? ErrorType { get; init; }

    /// <summary>
    /// Whether the shell should terminate after command execution.
    /// </summary>
    public bool ShouldTerminate { get; private init; }

    /// <summary>
    /// Creates a successful <see cref="CommandExecutionResult" /> that requests termination of the shell.
    /// </summary>
    /// <returns>
    /// The new <see cref="CommandExecutionResult" />.
    /// </returns>
    public static CommandExecutionResult FromTermination() => new()
    {
        Success = true,
        ShouldTerminate = true
    };

    /// <summary>
    /// Creates a successful <see cref="CommandExecutionResult" />.
    /// </summary>
    /// <returns>
    /// The new <see cref="CommandExecutionResult" />.
    /// </returns>
    public static CommandExecutionResult FromSuccess() => new() { Success = true };

    /// <summary>
    /// Creates a failed <see cref="CommandExecutionResult" /> with the specified failure reason.
    /// </summary>
    /// <param name="errorType">
    /// The type of the error.
    /// </param>
    /// <returns>
    /// The new <see cref="CommandExecutionResult" />.
    /// </returns>
    public static CommandExecutionResult FromFailure(CLIError errorType) => new()
    {
        Success = false,
        ErrorType = errorType
    };
}
