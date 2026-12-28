using System.Collections.ObjectModel;
using System.CommandLine.Parsing;
using Compy.CLI.Diagnostics;
using Compy.CLI.IO;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Compy.CLI.Commands;

public sealed class CommandHost
{
    private readonly IServiceProvider serviceProvider;
    private readonly ILogger logger;
    private readonly ICLIConsole console;
    private readonly ICommandInputParser parser;
    public CommandHost(IServiceProvider serviceProvider, ILogger logger, ICLIConsole console, ICommandInputParser parser)
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);
        ArgumentNullException.ThrowIfNull(logger);
        ArgumentNullException.ThrowIfNull(console);
        ArgumentNullException.ThrowIfNull(parser);

        this.serviceProvider = serviceProvider;
        this.logger = logger;
        this.console = console;
        this.parser = parser;
    }

    public async Task<int> Launch(string[] initialArgs)
    {
        if (initialArgs is null
            || initialArgs.Length == 0
            || initialArgs.All(static x => string.IsNullOrWhiteSpace(x)))
        {
            while (true)
            {
                this.console.Write("> ");
                string? input = this.console.ReadLine();

                if (input is null)
                {
                    break;
                }

                initialArgs = [.. CommandLineParser.SplitCommandLine(input)];

                if (initialArgs.Length == 0 || initialArgs.All(static x => string.IsNullOrWhiteSpace(x)))
                {
                    continue;
                }

                CommandExecutionResult result = await this.RunCommand(initialArgs).ConfigureAwait(false);

                if (result.ShouldTerminate)
                {
                    break;
                }

                if (!result.Success)
                {
                    this.console.WriteError(result.ErrorType.Message);
                }
            }
        }
        else
        {
            CommandExecutionResult result = await this.RunCommand(initialArgs).ConfigureAwait(false);

            if (!result.Success)
            {
                this.console.WriteError(result.ErrorType.Message);

                return result.ErrorType.Code;
            }

            return 0;
        }

        return 0;
    }

    private static Task<IReadOnlyDictionary<string, string>> GetCommandEnvironmentVariables(ICLICommand commandService)
    {
        Dictionary<string, string> environmentVariables = [with(StringComparer.OrdinalIgnoreCase)];
        foreach (string environmentVariable in commandService.EnvironmentVariables)
        {
            string? value = Environment.GetEnvironmentVariable(environmentVariable);

            if (value is not null)
            {
                environmentVariables[environmentVariable] = value;
            }
        }

        return Task.FromResult<IReadOnlyDictionary<string, string>>(new ReadOnlyDictionary<string, string>(environmentVariables));
    }

    private async Task<CommandExecutionResult> RunCommand(string[] args)
    {
        string command = args[0];

        if (string.IsNullOrWhiteSpace(command))
        {
            return CommandExecutionResult.FromFailure(new CLIError("Unknown Command", 1, "A command name must be specified."));
        }

        string[] commandArgs = args[1..];

        ICLICommand? commandService = this.serviceProvider.GetKeyedService<ICLICommand>(CommandIdentifier.Normalize(command));

        if (commandService is null)
        {
            return CommandExecutionResult.FromFailure(new CLIError("Unknown Command", 1, $"Unknown command \"{command}\". Use \"help\" for a list of available commands."));
        }

        IReadOnlyDictionary<string, string> environmentVariables = await GetCommandEnvironmentVariables(commandService).ConfigureAwait(false);

        CommandInputParseResult parseResult = this.parser.Parse(commandService, commandArgs, environmentVariables, this.logger);

        if (!parseResult.Success)
        {
            return CommandExecutionResult.FromFailure(parseResult.ErrorType);
        }

        return await commandService.Execute(parseResult.ParsedContext).ConfigureAwait(false);
    }
}
