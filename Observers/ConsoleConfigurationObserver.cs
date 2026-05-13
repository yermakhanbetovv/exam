using Exam.Interfaces;
namespace Exam.Observers;
public sealed class ConsoleConfigurationObserver(string componentName) : IConfigurationObserver
{
    public void OnConfigurationChanged(string key, string? oldValue, string newValue)
    {
        Console.WriteLine(
            $"[Observer:{componentName}] '{key}' updated from '{oldValue ?? "<null>"}' to '{newValue}'.");
    }
}
