using DailyNews.Api.Models;
using DailyNews.Api.Services;

namespace DailyNews.Api.Commands;

/// <summary>
/// Command implementation for HackerNews API
/// </summary>
public class HackerNewsCommand : INewsApiCommand
{
    private readonly HackerNewsService _service;
    private readonly ILogger<HackerNewsCommand> _logger;

    public HackerNewsCommand(HackerNewsService service, ILogger<HackerNewsCommand> logger)
    {
        _service = service;
        _logger = logger;
    }

    public async Task<List<Story>> GetRecentStoriesAsync(int count = 30)
    {
        _logger.LogInformation("Fetching {Count} recent stories from HackerNews", count);
        
        // Get the most recent story IDs
        var storyIds = await _service.GetRecentStoryIdsAsync();
        var topStoryIds = storyIds.Take(count).ToList();
        
        _logger.LogInformation("Retrieved {Count} story IDs, fetching details...", topStoryIds.Count);
        
        // Fetch story details concurrently
        var storyItems = await _service.GetItemsAsync(topStoryIds);
        
        // Convert to Story models
        var stories = storyItems
            .Select(item => _service.ConvertToStory(item))
            .Where(story => story != null)
            .ToList()!;
        
        _logger.LogInformation("Successfully retrieved {Count} stories", stories.Count);
        
        return stories;
    }

    public async Task<Story?> GetStoryAsync(int id)
    {
        _logger.LogInformation("Fetching story {StoryId} from HackerNews", id);
        
        var item = await _service.GetItemAsync(id);
        var story = _service.ConvertToStory(item);
        
        if (story == null)
        {
            _logger.LogWarning("Story {StoryId} not found or is not a valid story", id);
        }
        
        return story;
    }

    public async Task<List<Comment>> GetCommentsAsync(int storyId)
    {
        _logger.LogInformation("Fetching comments for story {StoryId} from HackerNews", storyId);
        
        // First get the story to get comment IDs
        var storyItem = await _service.GetItemAsync(storyId);
        
        if (storyItem?.Kids == null || !storyItem.Kids.Any())
        {
            _logger.LogInformation("Story {StoryId} has no comments", storyId);
            return new List<Comment>();
        }
        
        _logger.LogInformation("Story has {Count} top-level comments, fetching with nested replies...", storyItem.Kids.Count);
        
        // Fetch top-level comments with nested replies
        var commentItems = await _service.GetItemsAsync(storyItem.Kids);
        var commentTasks = commentItems.Select(item => _service.ConvertToCommentAsync(item, fetchReplies: true, maxDepth: 3));
        var comments = await Task.WhenAll(commentTasks);
        
        var result = comments.Where(c => c != null).ToList()!;
        
        _logger.LogInformation("Successfully retrieved {Count} comments", result.Count);
        
        return result;
    }
}
