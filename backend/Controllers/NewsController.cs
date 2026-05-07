using Microsoft.AspNetCore.Mvc;
using DailyNews.Api.Commands;
using DailyNews.Api.Models;

namespace DailyNews.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NewsController : ControllerBase
{
    private readonly NewsCommandFactory _commandFactory;
    private readonly ILogger<NewsController> _logger;

    public NewsController(NewsCommandFactory commandFactory, ILogger<NewsController> logger)
    {
        _commandFactory = commandFactory;
        _logger = logger;
    }

    /// <summary>
    /// Get recent stories from the specified news source
    /// </summary>
    /// <param name="source">News source (default: hackernews)</param>
    /// <param name="count">Number of stories to retrieve (default: 30)</param>
    [HttpGet("recent")]
    [ProducesResponseType(typeof(List<Story>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<Story>>> GetRecentStories(
        [FromQuery] string source = "hackernews",
        [FromQuery] int count = 30)
    {
        try
        {
            if (count <= 0 || count > 100)
            {
                return BadRequest("Count must be between 1 and 100");
            }

            var command = _commandFactory.GetCommand(source);
            var stories = await command.GetRecentStoriesAsync(count);
            
            return Ok(stories);
        }
        catch (NotSupportedException ex)
        {
            _logger.LogWarning(ex, "Unsupported news source requested: {Source}", source);
            return BadRequest(new { error = ex.Message, availableSources = _commandFactory.GetAvailableSources() });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching recent stories from {Source}", source);
            return StatusCode(500, new { error = "An error occurred while fetching stories" });
        }
    }

    /// <summary>
    /// Get a single story by ID
    /// </summary>
    /// <param name="id">Story ID</param>
    /// <param name="source">News source (default: hackernews)</param>
    [HttpGet("story/{id}")]
    [ProducesResponseType(typeof(Story), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<Story>> GetStory(
        int id,
        [FromQuery] string source = "hackernews")
    {
        try
        {
            var command = _commandFactory.GetCommand(source);
            var story = await command.GetStoryAsync(id);
            
            if (story == null)
            {
                return NotFound(new { error = $"Story {id} not found" });
            }
            
            return Ok(story);
        }
        catch (NotSupportedException ex)
        {
            _logger.LogWarning(ex, "Unsupported news source requested: {Source}", source);
            return BadRequest(new { error = ex.Message, availableSources = _commandFactory.GetAvailableSources() });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching story {StoryId} from {Source}", id, source);
            return StatusCode(500, new { error = "An error occurred while fetching the story" });
        }
    }

    /// <summary>
    /// Get comments for a specific story
    /// </summary>
    /// <param name="storyId">Story ID</param>
    /// <param name="source">News source (default: hackernews)</param>
    [HttpGet("comments/{storyId}")]
    [ProducesResponseType(typeof(List<Comment>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<Comment>>> GetComments(
        int storyId,
        [FromQuery] string source = "hackernews")
    {
        try
        {
            var command = _commandFactory.GetCommand(source);
            var comments = await command.GetCommentsAsync(storyId);
            
            return Ok(comments);
        }
        catch (NotSupportedException ex)
        {
            _logger.LogWarning(ex, "Unsupported news source requested: {Source}", source);
            return BadRequest(new { error = ex.Message, availableSources = _commandFactory.GetAvailableSources() });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching comments for story {StoryId} from {Source}", storyId, source);
            return StatusCode(500, new { error = "An error occurred while fetching comments" });
        }
    }

    /// <summary>
    /// Get list of available news sources
    /// </summary>
    [HttpGet("sources")]
    [ProducesResponseType(typeof(IEnumerable<string>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<string>> GetAvailableSources()
    {
        return Ok(_commandFactory.GetAvailableSources());
    }
}
