using Exam.Interfaces;
using System.Text.Json;

namespace Exam.Sources;

public sealed class JsonConfigurationSource(string filePath) : IConfigurationSource
{
    private readonly string _filePath = filePath;

    public string Name => $"JSON file ({Path.GetFileName(_filePath)})";

    public IDictionary<string, string> Load()
    {
        if (!File.Exists(_filePath))
        {
            Console.WriteLine($"JSON source not found: {_filePath}");
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }

        var json = File.ReadAllText(_filePath);

        if (string.IsNullOrWhiteSpace(json))
        {
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }

        return JsonSerializer.Deserialize<Dictionary<string, string>>(json)
               ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    }

    public void Save(IReadOnlyDictionary<string, string> configuration)
    {
        var directory = Path.GetDirectoryName(_filePath);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(configuration, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(_filePath, json);
        Console.WriteLine($"JSON configuration saved to {_filePath}");
    }
}
