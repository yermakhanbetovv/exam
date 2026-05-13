using Exam.Interfaces;
namespace Exam.Sources;

public sealed class DatabaseConfigurationSource : IConfigurationSource
{
    private readonly Dictionary<string, string> _fakeDatabase = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ConnectionString"] = "Server=fake;Database=ConfigDb;Trusted_Connection=True;",
        ["FeatureFlag"] = "true",
        ["MaxRetries"] = "5"
    };
    public string Name => "Mock database";



    public IDictionary<string, string> Load()
    {
        return new Dictionary<string, string>(_fakeDatabase, StringComparer.OrdinalIgnoreCase);
    }
    public void Save(IReadOnlyDictionary<string, string> configuration)
    {
        _fakeDatabase.Clear();
        foreach (var pair in configuration)
        {
            _fakeDatabase[pair.Key] = pair.Value;
        }

        Console.WriteLine($"Mock database updated with {_fakeDatabase.Count} records.");
    }
}
