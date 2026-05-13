using Exam.Interfaces;

namespace Exam.Observers;

public sealed class AuditConfigurationObserver : IConfigurationObserver
{
    public void OnConfigurationChanged(string key, string? oldValue, string newValue)
    {
        Console.WriteLine(
            $"[Audit] '{key}' changed from '{oldValue ?? "<null>"}' to '{newValue}'.");
    }
}
