namespace Exam.Interfaces;

public interface IConfigurationObserver
{
    void OnConfigurationChanged(string key, string? oldValue, string newValue);
}
