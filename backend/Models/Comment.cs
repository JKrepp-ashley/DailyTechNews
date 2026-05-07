namespace DailyNews.Api.Models;

/// <summary>
/// Represents a comment on a news story
/// Supports nested replies
/// </summary>
public class Comment
{
    public int Id { get; set; }
    
    public string By { get; set; } = string.Empty;
    
    public string Text { get; set; } = string.Empty;
    
    public long Time { get; set; }
    
    public int Parent { get; set; }
    
    public List<int> Kids { get; set; } = new();
    
    /// <summary>
    /// Nested comment replies
    /// </summary>
    public List<Comment> Replies { get; set; } = new();
    
    /// <summary>
    /// Computed property for display purposes
    /// </summary>
    public DateTime TimeStamp => DateTimeOffset.FromUnixTimeSeconds(Time).DateTime;
}
