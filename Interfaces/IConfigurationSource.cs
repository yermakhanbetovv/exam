namespace Exam.Interfaces;

public interface IConfigurationSource
{
    string Name { get; }

    IDictionary<string, string> Load();

    void Save(IReadOnlyDictionary<string, string> configuration);
}
