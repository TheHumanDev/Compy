namespace Compy.CLI.IO;

public interface ICLIConsole
{
    public void Write(string message);

    public void WriteLine(string message);

    public void WriteError(string message);

    public string? ReadLine();
}
