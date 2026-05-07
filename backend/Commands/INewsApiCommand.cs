using DailyNews.Api.Models;

namespace DailyNews.Api.Commands;

/// <summary>
/// Command interface for news API operations
/// Enables the Command Factory pattern to support multiple news sources
/// </summary>
public interface INewsApiCommand
{
    /// <summary>
    /// Fetch the most recent stories
    /// </summary>
    /// <param name="count">Number of stories to retrieve</param>
    /// <returns>List of recent stories</returns>
    Task<List<Story>> GetRecentStoriesAsync(int count = 30);
    
    /// <summary>
    /// Get a single story by ID
    /// </summary>
    /// <param name="id">Story ID</param>
    /// <returns>Story details</returns>
    Task<Story?> GetStoryAsync(int id);
    
    /// <summary>
    /// Get comments for a specific story
    /// </summary>
    /// <param name="storyId">Story ID</param>
    /// <returns>List of top-level comments (with nested replies)</returns>
    Task<List<Comment>> GetCommentsAsync(int storyId);
}
