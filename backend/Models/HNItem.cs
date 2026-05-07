using System.Text.Json.Serialization;

namespace DailyNews.Api.Models;

/// <summary>
/// Raw data model from HackerNews Firebase API
/// Maps directly to the JSON response
/// </summary>
public class HNItem
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;
    
    [JsonPropertyName("by")]
    public string? By { get; set; }
    
    [JsonPropertyName("time")]
    public long Time { get; set; }
    
    [JsonPropertyName("text")]
    public string? Text { get; set; }
    
    [JsonPropertyName("kids")]
    public List<int>? Kids { get; set; }
    
    [JsonPropertyName("url")]
    public string? Url { get; set; }
    
    [JsonPropertyName("score")]
    public int? Score { get; set; }
    
    [JsonPropertyName("title")]
    public string? Title { get; set; }
    
    [JsonPropertyName("descendants")]
    public int? Descendants { get; set; }
    
    [JsonPropertyName("parent")]
    public int? Parent { get; set; }
    
    [JsonPropertyName("deleted")]
    public bool? Deleted { get; set; }
    
    [JsonPropertyName("dead")]
    public bool? Dead { get; set; }
}
