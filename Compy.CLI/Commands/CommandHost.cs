using System.Collections.ObjectModel;
using System.CommandLine.Parsing;
using Compy.CLI.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Compy.CLI.Commands;

public sealed class CommandHost
{
    private readonly IServiceProvider serviceProvider;
    private readonly ILogger logger;
    public CommandHost(IServiceProvider serviceProvider, ILogger logger)
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);
        ArgumentNullException.ThrowIfNull(logger);

        this.serviceProvider = serviceProvider;
        this.logger = logger;
    }

    public async Task<int> Launch(string[] initialArgs)
    {
        if (initialArgs is null
            || initialArgs.Length == 0
            || initialArgs.All(static x => string.IsNullOrWhiteSpace(x)))
        {
            while (true)
            {
                Console.Write("> ");
                string? input = Console.ReadLine();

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
                    ConsoleColor previousColor = Console.ForegroundColor;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(result.ErrorType.Message);
                    Console.ForegroundColor = previousColor;
                }
            }
        }
        else
        {
            CommandExecutionResult result = await this.RunCommand(initialArgs).ConfigureAwait(false);

            if (!result.Success)
            {
                ConsoleColor previousColor = Console.ForegroundColor;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(result.ErrorType.Message);
                Console.ForegroundColor = previousColor;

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

        string[] commandArgs = args[1..];

        ICLICommand? commandService = this.serviceProvider.GetKeyedService<ICLICommand>(command);

        if (commandService is null)
        {
            return CommandExecutionResult.FromFailure(new CLIError("Unknown Command", 1, $"Unknown command \"{command}\". Use \"help\" for a list of available commands."));
        }

        IReadOnlyDictionary<string, string> environmentVariables = await GetCommandEnvironmentVariables(commandService).ConfigureAwait(false);

        CommandInputParseResult parseResult = await this.TryCreateContextFromRawInput(commandService, commandArgs, environmentVariables).ConfigureAwait(false);

        if (!parseResult.Success)
        {
            return CommandExecutionResult.FromFailure(parseResult.ErrorType);
        }

        return await commandService.Execute(parseResult.ParsedContext).ConfigureAwait(false);
    }

    private Task<CommandInputParseResult> TryCreateContextFromRawInput(ICLICommand commandService, string[] args, IReadOnlyDictionary<string, string> environmentVariables)
    {
        Dictionary<string, string> arguments = [with(StringComparer.OrdinalIgnoreCase)];

        HashSet<string> flags = [with(StringComparer.OrdinalIgnoreCase)];

        string? key = null;

        bool isFirstArgument = true;

        string? rawInput = null;

        foreach (string arg in args)
        {
            if (key is not null)
            {
                arguments[key] = arg;
                key = null;
                isFirstArgument = false;
                continue;
            }

            if (arg.StartsWith("--", StringComparison.Ordinal))
            {
                key = arg[2..];

                if (!commandService.Parameters.Any(parameter => parameter.Name.Equals(key, StringComparison.OrdinalIgnoreCase) && !parameter.IsFlag))
                {
                    return Task.FromResult(CommandInputParseResult.FromFailure(new CLIError("Invalid Parameter Syntax", 2, $"Invalid key \"{arg}\".")));
                }

                isFirstArgument = false;
                continue;
            }
            else if (arg.StartsWith('-', StringComparison.Ordinal))
            {
                string flag = arg[1..];

                flags.Add(flag);

                if (!commandService.Parameters.Any(argument => argument.Name.Equals(flag, StringComparison.OrdinalIgnoreCase) && argument.IsFlag))
                {
                    return Task.FromResult(CommandInputParseResult.FromFailure(new CLIError("Invalid Parameter Syntax", 2, $"Invalid flag \"{arg}\".")));
                }

                isFirstArgument = false;
                continue;
            }
            else
            {
                if (isFirstArgument && commandService.AllowsUnnamedParameter)
                {
                    rawInput = arg;
                    isFirstArgument = false;
                }
                else
                {
                    return Task.FromResult(CommandInputParseResult.FromFailure(new CLIError("Invalid Parameter Syntax", 2, $"Invalid parameter {arg} with no key specified. Please use key value pairs (--key \"value\") or flags (-debug).")));
                }
            }
        }

        if (key is not null)
        {
            return Task.FromResult(CommandInputParseResult.FromFailure(new CLIError("Invalid Parameter Syntax", 2, $"Missing value for parameter \"--{key}\".")));
        }

        return Task.FromResult(CommandInputParseResult.FromSuccess(new CompyCommandContext(this.logger, arguments, flags, environmentVariables, rawInput)));
    }
}
