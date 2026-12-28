namespace Compy.CLI.Commands;

internal sealed class HelpCommand : ICLICommand
{
    public string Name => throw new NotImplementedException();

    public IReadOnlyList<string> Aliases => throw new NotImplementedException();

    public string Description => throw new NotImplementedException();

    public IReadOnlyList<CommandParameter> Parameters => throw new NotImplementedException();

    public IReadOnlyList<string> EnvironmentVariables => throw new NotImplementedException();

    public bool AllowsUnnamedParameter => throw new NotImplementedException();

    public Task<CommandExecutionResult> Execute(ICommandContext context) => throw new NotImplementedException();
}
