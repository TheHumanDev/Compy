namespace Compy.CLI.Commands;

internal static class CommandIdentifier
{
    public static string Normalize(string identifier)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(identifier);

        return identifier.ToUpperInvariant();
    }
}
