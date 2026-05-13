using Exam.Observers;
using Exam.Services;

namespace Exam;

internal static class Program
{
    private static void Main()
    {
        Environment.SetEnvironmentVariable("APP_ApplicationMode", "Production");
        Environment.SetEnvironmentVariable("APP_SupportEmail", "support@exam.local");

        var manager = ConfigurationManager.Instance;

        manager.Subscribe(new ConsoleConfigurationObserver("UI module"));

        manager.Subscribe(new ConsoleConfigurationObserver("Background worker"));

        manager.Subscribe(new AuditConfigurationObserver());

        manager.Initialize();

        Console.WriteLine();
        Console.WriteLine("Initial values:");

        Console.WriteLine($"ApplicationName: {manager.GetValue("ApplicationName")}");

        Console.WriteLine($"ApplicationMode: {manager.GetValue("ApplicationMode")}");

        Console.WriteLine($"ConnectionString: {manager.GetValue("ConnectionString")}");

        Console.WriteLine($"FeatureFlag: {manager.GetValue("FeatureFlag")}");

        Console.WriteLine();

        Console.WriteLine("Updating configuration:");

        manager.SetValue("ApplicationMode", "Staging");
        manager.SetValue("Theme", "Dark");
        manager.SetValue("NewSetting", "Enabled");

        Console.WriteLine();
        manager.Persist();

        var sameManager = ConfigurationManager.Instance;
        Console.WriteLine();
        Console.WriteLine($"Singleton reused: {ReferenceEquals(manager, sameManager)}");

        sameManager.Initialize();



        Console.WriteLine();
        Console.WriteLine("Final values:");
        Console.WriteLine($"ApplicationMode: {sameManager.GetValue("ApplicationMode")}");
        Console.WriteLine($"Theme: {sameManager.GetValue("Theme")}");
        Console.WriteLine($"NewSetting: {sameManager.GetValue("NewSetting")}");
    }
}
