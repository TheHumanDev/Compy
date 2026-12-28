namespace Compy.CLI.Commands;

public readonly record struct CommandParameter(string Name, bool IsFlag, string Description);
