using Compy.CLI.Diagnostics;
using Microsoft.Extensions.Logging;

namespace Compy.CLI.Commands;

public sealed class CommandInputParser : ICommandInputParser
{
    public CommandInputParseResult Parse(
        ICLICommand command,
        IReadOnlyList<string> args,
        IReadOnlyDictionary<string, string> environmentVariables,
        ILogger logger)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(environmentVariables);
        ArgumentNullException.ThrowIfNull(logger);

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

                if (!command.Parameters.Any(parameter => parameter.Name.Equals(key, StringComparison.OrdinalIgnoreCase) && !parameter.IsFlag))
                {
                    return CommandInputParseResult.FromFailure(new CLIError("Invalid Parameter Syntax", 2, $"Invalid key \"{arg}\"."));
                }

                isFirstArgument = false;
                continue;
            }
            else if (arg.StartsWith('-', StringComparison.Ordinal))
            {
                string flag = arg[1..];

                flags.Add(flag);

                if (!command.Parameters.Any(argument => argument.Name.Equals(flag, StringComparison.OrdinalIgnoreCase) && argument.IsFlag))
                {
                    return CommandInputParseResult.FromFailure(new CLIError("Invalid Parameter Syntax", 2, $"Invalid flag \"{arg}\"."));
                }

                isFirstArgument = false;
                continue;
            }
            else
            {
                if (isFirstArgument && command.AllowsUnnamedParameter)
                {
                    rawInput = arg;
                    isFirstArgument = false;
                }
                else
                {
                    return CommandInputParseResult.FromFailure(new CLIError("Invalid Parameter Syntax", 2, $"Invalid parameter {arg} with no key specified. Please use key value pairs (--key \"value\") or flags (-debug)."));
                }
            }
        }

        if (key is not null)
        {
            return CommandInputParseResult.FromFailure(new CLIError("Invalid Parameter Syntax", 2, $"Missing value for parameter \"--{key}\"."));
        }

        return CommandInputParseResult.FromSuccess(new CompyCommandContext(logger, arguments, flags, environmentVariables, rawInput));
    }
}
