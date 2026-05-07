using System.Text.Json;
using DailyNews.Api.Models;

namespace DailyNews.Api.Services;

/// <summary>
/// Service for interacting with the HackerNews Firebase API
/// </summary>
public class HackerNewsService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<HackerNewsService> _logger;
    private const string BaseUrl = "https://hacker-news.firebaseio.com/v0";

    public HackerNewsService(HttpClient httpClient, ILogger<HackerNewsService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;

        // Ensure no default credentials are used
        _httpClient.DefaultRequestHeaders.Clear();
    }

    /// <summary>
    /// Get IDs of the most recent stories
    /// </summary>
    public async Task<List<int>> GetRecentStoryIdsAsync()
    {
        try
        {
            var url = $"{BaseUrl}/newstories.json";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            
            var json = await response.Content.ReadAsStringAsync();
            var ids = JsonSerializer.Deserialize<List<int>>(json);
            
            return ids ?? new List<int>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching recent story IDs from HackerNews");
            throw;
        }
    }

    /// <summary>
    /// Get a single item (story or comment) by ID
    /// </summary>
    public async Task<HNItem?> GetItemAsync(int id)
    {
        try
        {
            var url = $"{BaseUrl}/item/{id}.json";
            var response = await _httpClient.GetAsync(url);
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Item {ItemId} not found or error occurred", id);
                return null;
            }
            
            var json = await response.Content.ReadAsStringAsync();
            var item = JsonSerializer.Deserialize<HNItem>(json);
            
            return item;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching item {ItemId} from HackerNews", id);
            return null;
        }
    }

    /// <summary>
    /// Get multiple items concurrently
    /// </summary>
    public async Task<List<HNItem>> GetItemsAsync(IEnumerable<int> ids, int maxConcurrency = 10)
    {
        var semaphore = new SemaphoreSlim(maxConcurrency);
        var tasks = ids.Select(async id =>
        {
            await semaphore.WaitAsync();
            try
            {
                return await GetItemAsync(id);
            }
            finally
            {
                semaphore.Release();
            }
        });

        var items = await Task.WhenAll(tasks);
        return items.Where(item => item != null).ToList()!;
    }

    /// <summary>
    /// Convert HNItem to Story model
    /// </summary>
    public Story? ConvertToStory(HNItem? item)
    {
        if (item == null || item.Type != "story") return null;

        return new Story
        {
            Id = item.Id,
            Title = item.Title ?? "",
            By = item.By ?? "unknown",
            Url = item.Url,
            Score = item.Score ?? 0,
            Time = item.Time,
            Descendants = item.Descendants ?? 0,
            Kids = item.Kids ?? new List<int>(),
            Text = item.Text
        };
    }

    /// <summary>
    /// Convert HNItem to Comment model (with optional nested replies)
    /// </summary>
    public async Task<Comment?> ConvertToCommentAsync(HNItem? item, bool fetchReplies = false, int maxDepth = 3, int currentDepth = 0)
    {
        if (item == null || item.Type != "comment") return null;
        
        // Skip deleted or dead comments
        if (item.Deleted == true || item.Dead == true) return null;

        var comment = new Comment
        {
            Id = item.Id,
            By = item.By ?? "deleted",
            Text = item.Text ?? "[deleted]",
            Time = item.Time,
            Parent = item.Parent ?? 0,
            Kids = item.Kids ?? new List<int>()
        };

        // Recursively fetch nested replies if requested and within depth limit
        if (fetchReplies && item.Kids?.Any() == true && currentDepth < maxDepth)
        {
            var replyItems = await GetItemsAsync(item.Kids, maxConcurrency: 5);
            var replyTasks = replyItems.Select(r => ConvertToCommentAsync(r, fetchReplies: true, maxDepth, currentDepth + 1));
            var replies = await Task.WhenAll(replyTasks);
            comment.Replies = replies.Where(r => r != null).ToList()!;
        }

        return comment;
    }
}
