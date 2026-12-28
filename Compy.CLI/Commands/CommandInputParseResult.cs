using System.Diagnostics.CodeAnalysis;
using Compy.CLI.Diagnostics;

namespace Compy.CLI.Commands;

/// <summary>
/// The result of the parsing of raw input into an <see cref="ICommandContext"/>.
/// </summary>
public sealed class CommandInputParseResult
{
    /// <summary>
    /// Creates a new instance of <see cref="CommandInputParseResult" />.
    /// </summary>
    private CommandInputParseResult() { }

    /// <summary>
    /// True if the parsing was successful. False otherwise.
    /// </summary>
    [MemberNotNullWhen(false, nameof(ErrorType))]
    [MemberNotNullWhen(true, nameof(ParsedContext))]
    public bool Success { get; init; }

    /// <summary>
    /// The parsed context.
    /// </summary>
    public ICommandContext? ParsedContext { get; init; }

    /// <summary>
    /// The type of the error.
    /// </summary>
    public CLIError? ErrorType { get; init; }

    /// <summary>
    /// Creates a successful <see cref="CommandInputParseResult" />.
    /// </summary>
    /// <param name="parsedContext">
    /// The parsed context.
    /// </param>
    /// <returns>
    /// The new <see cref="CommandInputParseResult" />.
    /// </returns>
    public static CommandInputParseResult FromSuccess(ICommandContext parsedContext) => new() { Success = true, ParsedContext = parsedContext };

    /// <summary>
    /// Creates a failed <see cref="CommandInputParseResult" /> with the specified failure reason.
    /// </summary>
    /// <param name="errorType">
    /// The type of the error.
    /// </param>
    /// <returns>
    /// The new <see cref="CommandInputParseResult" />.
    /// </returns>
    public static CommandInputParseResult FromFailure(CLIError errorType) => new()
    {
        Success = false,
        ErrorType = errorType
    };
}
