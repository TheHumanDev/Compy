namespace Compy.CLI.Diagnostics;

/// <summary>
/// Represents an error emitted by the CLI. When not in an interactive shell, CLI errors
/// are almost universally grounds for program exit. Otherwise, they normally emit the
/// error as a response in the shell.
/// </summary>
/// <param name="Name">
/// The name of the error.
/// </param>
/// <param name="Code">
/// The error code. This is the exit code when the error causes the program to close.
/// </param>
/// <param name="Message">
/// The descriptive message that explains what the error means.
/// </param>
public sealed record CLIError(string Name, int Code, string Message);
