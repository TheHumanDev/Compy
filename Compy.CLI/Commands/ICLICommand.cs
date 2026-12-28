namespace Compy.CLI.Commands;

/// <summary>
/// Represents a command that can be passed to the program.
/// </summary>
public interface ICLICommand
{
    /// <summary>
    /// The name of the command.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// The list of recognized parameters for this command.
    /// </summary>
    public IReadOnlyList<CommandParameter> Parameters { get; }

    /// <summary>
    /// Alternate names for the command.
    /// </summary>
    public IReadOnlyList<string> Aliases { get; }

    /// <summary>
    /// Environment variables relevant to the command.
    /// </summary>
    public IReadOnlyList<string> EnvironmentVariables { get; }

    /// <summary>
    /// The description of the command used for help messages.
    /// </summary>
    public string Description { get; }

    /// <summary>
    /// True if the command allows an unnamed parameter as its primary input. False otherwise.
    /// </summary>
    public bool AllowsUnnamedParameter { get; }

    /// <summary>
    /// Executes the command with the given context, then returns a result
    /// denoting success or failure.
    /// </summary>
    /// <param name="context">
    /// The command context that contains environmental state and arguments.
    /// </param>
    /// <returns>
    /// An awaitable <see cref="Task"/> that returns the result.
    /// </returns>
    public Task<CommandExecutionResult> Execute(ICommandContext context);
}
