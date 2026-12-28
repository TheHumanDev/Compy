namespace Compy.CLI.IO;

public sealed class CLIConsole : ICLIConsole
{
    public string? ReadLine() => Console.ReadLine();
    public void Write(string message) => Console.Write("> ");
    public void WriteError(string message)
    {
        ConsoleColor previousColor = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ForegroundColor = previousColor;
    }
    public void WriteLine(string message) => throw new NotImplementedException();
}
