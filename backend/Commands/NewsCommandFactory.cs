namespace DailyNews.Api.Commands;

/// <summary>
/// Factory for creating news API command instances
/// This enables easy extension to support multiple news sources (Reddit, Dev.to, etc.)
/// </summary>
public class NewsCommandFactory
{
    private readonly IServiceProvider _serviceProvider;
    private readonly Dictionary<string, Type> _commandRegistry = new();

    public NewsCommandFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        
        // Register available command implementations
        RegisterCommand("hackernews", typeof(HackerNewsCommand));
        // Future: RegisterCommand("reddit", typeof(RedditCommand));
        // Future: RegisterCommand("devto", typeof(DevToCommand));
    }

    /// <summary>
    /// Register a command implementation for a specific news source
    /// </summary>
    public void RegisterCommand(string source, Type commandType)
    {
        if (!typeof(INewsApiCommand).IsAssignableFrom(commandType))
        {
            throw new ArgumentException($"Command type must implement {nameof(INewsApiCommand)}", nameof(commandType));
        }
        
        _commandRegistry[source.ToLowerInvariant()] = commandType;
    }

    /// <summary>
    /// Get a command instance for the specified news source
    /// </summary>
    /// <param name="source">News source identifier (e.g., "hackernews", "reddit")</param>
    /// <returns>Command instance</returns>
    public INewsApiCommand GetCommand(string source = "hackernews")
    {
        var normalizedSource = source.ToLowerInvariant();
        
        if (!_commandRegistry.TryGetValue(normalizedSource, out var commandType))
        {
            throw new NotSupportedException($"News source '{source}' is not supported. Available sources: {string.Join(", ", _commandRegistry.Keys)}");
        }

        var command = _serviceProvider.GetService(commandType) as INewsApiCommand;
        
        if (command == null)
        {
            throw new InvalidOperationException($"Failed to create command instance for source '{source}'. Ensure the command is registered in DI container.");
        }

        return command;
    }

    /// <summary>
    /// Get all available news sources
    /// </summary>
    public IEnumerable<string> GetAvailableSources() => _commandRegistry.Keys;
}
