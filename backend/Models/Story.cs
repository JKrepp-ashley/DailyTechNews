namespace DailyNews.Api.Models;

/// <summary>
/// Represents a news story from any news API source
/// </summary>
public class Story
{
    public int Id { get; set; }
    
    public string Title { get; set; } = string.Empty;
    
    public string By { get; set; } = string.Empty;
    
    public string? Url { get; set; }
    
    public int Score { get; set; }
    
    public long Time { get; set; }
    
    public int Descendants { get; set; }
    
    public List<int> Kids { get; set; } = new();
    
    public string? Text { get; set; }
    
    /// <summary>
    /// Computed property for display purposes
    /// </summary>
    public DateTime TimeStamp => DateTimeOffset.FromUnixTimeSeconds(Time).DateTime;
}
