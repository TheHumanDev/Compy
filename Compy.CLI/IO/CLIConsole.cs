namespace Compy.CLI.IO;

public sealed class CLIConsole : ICLIConsole
{
    public string? ReadLine() => Console.ReadLine();
    public void Write(string message) => Console.Write(message);
    public void WriteError(string message)
    {
        if (Console.IsErrorRedirected)
        {
            Console.Error.WriteLine(message);
            return;
        }

        ConsoleColor previousColor = Console.ForegroundColor;

        try
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Error.WriteLine(message);
        }
        finally
        {
            Console.ForegroundColor = previousColor;
        }
    }
    public void WriteLine(string message) => Console.WriteLine(message);
}
