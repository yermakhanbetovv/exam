using Exam.Interfaces;

namespace Exam.Services;

public sealed class ConfigurationManager
{
    private static readonly object InstanceLock = new();
    private static ConfigurationManager? _instance;

    private readonly object _syncRoot = new();
    private readonly Dictionary<string, string> _configuration = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<IConfigurationObserver> _observers = [];
    private List<IConfigurationSource> _sources = [];
    private bool _isInitialized;

    // Singleton is used so the whole application works with one shared configuration state.
    private ConfigurationManager()
    {
    }

    public static ConfigurationManager Instance
    {
        get
        {
            // lock guarantees that only one thread can create the instance at a time.
            lock (InstanceLock)
            {
                _instance ??= new ConfigurationManager();
                return _instance;
            }
        }
    }

    public void Initialize()
    {
        lock (_syncRoot)
        {
            if (_isInitialized)
            {
                Console.WriteLine("ConfigurationManager is already initialized. Existing state is reused.");
                return;
            }

            // Factory Method centralizes creation of supported configuration sources.
            _sources = [.. ConfigurationSourceFactory.CreateDefaultSources()];

            Console.WriteLine("Initializing configuration manager...");

            foreach (var source in _sources)
            {
                Console.WriteLine($"Loading settings from {source.Name}...");

                foreach (var pair in source.Load())
                {
                    // Later sources override earlier ones, which gives us predictable precedence.
                    _configuration[pair.Key] = pair.Value;
                }
            }

            _isInitialized = true;
            Console.WriteLine($"Configuration loaded. Total keys: {_configuration.Count}");
        }
    }

    public string? GetValue(string key)
    {
        EnsureInitialized();

        lock (_syncRoot)
        {
            return _configuration.TryGetValue(key, out var value) ? value : null;
        }
    }

    public void SetValue(string key, string value)
    {
        EnsureInitialized();

        List<IConfigurationObserver> observersSnapshot;
        string? oldValue;

        lock (_syncRoot)
        {
            _configuration.TryGetValue(key, out oldValue);
            _configuration[key] = value;

            Console.WriteLine(
                $"Configuration changed: '{key}' = '{value}'" +
                (oldValue is null ? " (new value)" : $" (previous value: '{oldValue}')"));

            observersSnapshot = [.. _observers];
        }

        // Observer keeps dependent components decoupled from the manager.
        foreach (var observer in observersSnapshot)
        {
            observer.OnConfigurationChanged(key, oldValue, value);
        }
    }

    public void Persist()
    {
        EnsureInitialized();

        Dictionary<string, string> snapshot;
        List<IConfigurationSource> sourcesSnapshot;

        lock (_syncRoot)
        {
            snapshot = new Dictionary<string, string>(_configuration, StringComparer.OrdinalIgnoreCase);
            sourcesSnapshot = [.. _sources];
        }

        foreach (var source in sourcesSnapshot)
        {
            Console.WriteLine($"Persisting settings to {source.Name}...");
            source.Save(snapshot);
        }
    }

    public void Subscribe(IConfigurationObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);

        lock (_syncRoot)
        {
            if (!_observers.Contains(observer))
            {
                _observers.Add(observer);
            }
        }
    }

    public void Unsubscribe(IConfigurationObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);

        lock (_syncRoot)
        {
            _observers.Remove(observer);
        }
    }

    private void EnsureInitialized()
    {
        if (_isInitialized)
        {
            return;
        }

        Initialize();
    }
}
