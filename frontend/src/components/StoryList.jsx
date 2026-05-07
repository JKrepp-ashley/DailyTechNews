import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import api from '../services/api';
import './StoryList.css';

const StoryList = () => {
  const [stories, setStories] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  const fetchStories = async () => {
    setLoading(true);
    setError(null);
    
    try {
      const data = await api.getRecentStories(30);
      setStories(data);
    } catch (err) {
      setError('Failed to load stories. Please try again.');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchStories();
  }, []);

  const formatTime = (timestamp) => {
    const date = new Date(timestamp);
    const now = new Date();
    const diffMs = now - date;
    const diffMins = Math.floor(diffMs / 60000);
    const diffHours = Math.floor(diffMins / 60);
    const diffDays = Math.floor(diffHours / 24);

    if (diffMins < 60) return `${diffMins} minutes ago`;
    if (diffHours < 24) return `${diffHours} hours ago`;
    return `${diffDays} days ago`;
  };

  if (loading) {
    return (
      <div className="loading-container">
        <div className="loading-spinner"></div>
        <p>Loading stories...</p>
      </div>
    );
  }

  if (error) {
    return (
      <div className="error-container">
        <p className="error-message">{error}</p>
        <button onClick={fetchStories} className="refresh-button">
          Try Again
        </button>
      </div>
    );
  }

  return (
    <div className="story-list-container">
      <header className="header">
        <h1 className="title">
          <span className="logo">Y</span> Hacker News
        </h1>
        <button onClick={fetchStories} className="refresh-button" title="Refresh stories">
          ↻ Refresh
        </button>
      </header>

      <div className="story-list">
        {stories.map((story, index) => (
          <div key={story.id} className="story-item">
            <div className="story-rank">{index + 1}.</div>
            <div className="story-content">
              <div className="story-title-row">
                {story.url ? (
                  <a 
                    href={story.url} 
                    target="_blank" 
                    rel="noopener noreferrer" 
                    className="story-title"
                  >
                    {story.title}
                  </a>
                ) : (
                  <Link to={`/story/${story.id}`} className="story-title">
                    {story.title}
                  </Link>
                )}
                {story.url && (
                  <span className="story-domain">
                    ({new URL(story.url).hostname.replace('www.', '')})
                  </span>
                )}
              </div>
              <div className="story-meta">
                {story.score} points by {story.by} {formatTime(story.timeStamp)} | {' '}
                <Link to={`/story/${story.id}`} className="comments-link">
                  {story.descendants} comments
                </Link>
              </div>
            </div>
          </div>
        ))}
      </div>

      <footer className="footer">
        <p>Showing {stories.length} most recent stories from Hacker News</p>
      </footer>
    </div>
  );
};

export default StoryList;
