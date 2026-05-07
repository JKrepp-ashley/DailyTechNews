import { useState, useEffect } from 'react';
import { useParams, Link } from 'react-router-dom';
import api from '../services/api';
import Comment from './Comment';
import './StoryDetail.css';

const StoryDetail = () => {
  const { id } = useParams();
  const [story, setStory] = useState(null);
  const [comments, setComments] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    const fetchStoryAndComments = async () => {
      setLoading(true);
      setError(null);

      try {
        const [storyData, commentsData] = await Promise.all([
          api.getStory(id),
          api.getComments(id)
        ]);

        setStory(storyData);
        setComments(commentsData);
      } catch (err) {
        setError('Failed to load story details. Please try again.');
        console.error(err);
      } finally {
        setLoading(false);
      }
    };

    fetchStoryAndComments();
  }, [id]);

  const formatTime = (timestamp) => {
    const date = new Date(timestamp);
    return date.toLocaleString();
  };

  if (loading) {
    return (
      <div className="loading-container">
        <div className="loading-spinner"></div>
        <p>Loading story...</p>
      </div>
    );
  }

  if (error || !story) {
    return (
      <div className="error-container">
        <p className="error-message">{error || 'Story not found'}</p>
        <Link to="/" className="back-link">← Back to stories</Link>
      </div>
    );
  }

  return (
    <div className="story-detail-container">
      <header className="header">
        <Link to="/" className="back-link">← Back to stories</Link>
      </header>

      <div className="story-detail">
        <h1 className="story-title">
          {story.url ? (
            <a href={story.url} target="_blank" rel="noopener noreferrer">
              {story.title}
            </a>
          ) : (
            story.title
          )}
        </h1>

        <div className="story-meta">
          {story.score} points by <strong>{story.by}</strong> on {formatTime(story.timeStamp)}
          {story.url && (
            <span className="story-domain">
              {' '}| <a href={story.url} target="_blank" rel="noopener noreferrer">
                {new URL(story.url).hostname.replace('www.', '')}
              </a>
            </span>
          )}
        </div>

        {story.text && (
          <div 
            className="story-text" 
            dangerouslySetInnerHTML={{ __html: story.text }}
          />
        )}

        <div className="comments-section">
          <h2>{comments.length} comments</h2>
          
          {comments.length === 0 ? (
            <p className="no-comments">No comments yet.</p>
          ) : (
            <div className="comments-list">
              {comments.map(comment => (
                <Comment key={comment.id} comment={comment} />
              ))}
            </div>
          )}
        </div>
      </div>
    </div>
  );
};

export default StoryDetail;
