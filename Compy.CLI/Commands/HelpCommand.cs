using System.Collections.ObjectModel;

namespace Compy.CLI.Commands;

internal sealed class HelpCommand : ICLICommand
{
    /// <inheritdoc />
    public string Name { get; } = "help";

    /// <inheritdoc />
    public IReadOnlyList<string> Aliases { get; } = new ReadOnlyCollection<string>(["?"]);

    /// <inheritdoc />
    public string Description { get; } = "Lists available commands; Describes commands and their usage.";

    /// <inheritdoc />
    public IReadOnlyList<CommandParameter> Parameters { get; } = new ReadOnlyCollection<CommandParameter>(
    [
        new("CommandName", false, "The name of the command to give help information for.")
    ]);

    /// <inheritdoc />
    public IReadOnlyList<string> EnvironmentVariables { get; } = new ReadOnlyCollection<string>([]);

    /// <inheritdoc />
    public bool AllowsUnnamedParameter { get; } = true;

    /// <inheritdoc />
    public Task<CommandExecutionResult> Execute(ICommandContext context)
    {
        // TODO: Emit available commands here.

        return Task.FromResult(CommandExecutionResult.FromSuccess());
    }
}
