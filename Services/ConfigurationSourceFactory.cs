using Exam.Interfaces;
using Exam.Sources;

namespace Exam.Services;

public static class ConfigurationSourceFactory
{
    public static IReadOnlyList<IConfigurationSource> CreateDefaultSources()
    {
        return
        [
            CreateSource(ConfigurationSourceType.Json, ResolveJsonPath("appsettings.json")),
            CreateSource(ConfigurationSourceType.Database),
            CreateSource(ConfigurationSourceType.Environment)
        ];
    }

    public static IConfigurationSource CreateSource(ConfigurationSourceType sourceType, string? argument = null)
    {
        return sourceType switch
        {
            ConfigurationSourceType.Json => new JsonConfigurationSource(
                string.IsNullOrWhiteSpace(argument)
                    ? ResolveJsonPath("appsettings.json")
                    : argument),
            ConfigurationSourceType.Environment => new EnvironmentConfigurationSource(),
            ConfigurationSourceType.Database => new DatabaseConfigurationSource(),
            _ => throw new ArgumentOutOfRangeException(nameof(sourceType), sourceType, "Unsupported source type.")
        };
    }

    private static string ResolveJsonPath(string fileName)
    {
        var workingDirectoryPath = Path.Combine(Directory.GetCurrentDirectory(), fileName);

        if (File.Exists(workingDirectoryPath))
        {
            return workingDirectoryPath;
        }

        return Path.Combine(AppContext.BaseDirectory, fileName);
    }
}
