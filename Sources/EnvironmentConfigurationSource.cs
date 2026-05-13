using Exam.Interfaces;
using System.Collections;

namespace Exam.Sources;

public sealed class EnvironmentConfigurationSource : IConfigurationSource
{
    private const string Prefix = "APP_";

    public string Name => "Environment variables";

    public IDictionary<string, string> Load()
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var variables = Environment.GetEnvironmentVariables();

        foreach (DictionaryEntry entry in variables)
        {
            var key = entry.Key?.ToString();
            var value = entry.Value?.ToString();

            if (string.IsNullOrWhiteSpace(key) || value is null)
            {
                continue;
            }

            if (!key.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            result[key[Prefix.Length..]] = value;
        }

        return result;
    }

    public void Save(IReadOnlyDictionary<string, string> configuration)
    {
        foreach (var pair in configuration)
        {
            Environment.SetEnvironmentVariable($"{Prefix}{pair.Key}", pair.Value);
        }

        Console.WriteLine("Environment variables refreshed for the current process.");
    }
}
