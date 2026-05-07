const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000';

/**
 * API client for DailyNews backend
 */
class NewsApi {
  constructor() {
    this.baseUrl = API_BASE_URL;
  }

  /**
   * Fetch recent stories
   * @param {number} count - Number of stories to fetch
   * @param {string} source - News source (default: hackernews)
   * @returns {Promise<Array>}
   */
  async getRecentStories(count = 30, source = 'hackernews') {
    try {
      const response = await fetch(
        `${this.baseUrl}/api/news/recent?count=${count}&source=${source}`
      );
      
      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
      }
      
      return await response.json();
    } catch (error) {
      console.error('Error fetching recent stories:', error);
      throw error;
    }
  }

  /**
   * Fetch a single story by ID
   * @param {number} id - Story ID
   * @param {string} source - News source (default: hackernews)
   * @returns {Promise<Object>}
   */
  async getStory(id, source = 'hackernews') {
    try {
      const response = await fetch(
        `${this.baseUrl}/api/news/story/${id}?source=${source}`
      );
      
      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
      }
      
      return await response.json();
    } catch (error) {
      console.error(`Error fetching story ${id}:`, error);
      throw error;
    }
  }

  /**
   * Fetch comments for a story
   * @param {number} storyId - Story ID
   * @param {string} source - News source (default: hackernews)
   * @returns {Promise<Array>}
   */
  async getComments(storyId, source = 'hackernews') {
    try {
      const response = await fetch(
        `${this.baseUrl}/api/news/comments/${storyId}?source=${source}`
      );
      
      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
      }
      
      return await response.json();
    } catch (error) {
      console.error(`Error fetching comments for story ${storyId}:`, error);
      throw error;
    }
  }

  /**
   * Get available news sources
   * @returns {Promise<Array>}
   */
  async getAvailableSources() {
    try {
      const response = await fetch(`${this.baseUrl}/api/news/sources`);
      
      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
      }
      
      return await response.json();
    } catch (error) {
      console.error('Error fetching available sources:', error);
      throw error;
    }
  }
}

// Export singleton instance
export default new NewsApi();
