import { useState } from 'react';
import './Comment.css';

const Comment = ({ comment, depth = 0 }) => {
  const [collapsed, setCollapsed] = useState(false);

  const formatTime = (timestamp) => {
    const date = new Date(timestamp);
    const now = new Date();
    const diffMs = now - date;
    const diffMins = Math.floor(diffMs / 60000);
    const diffHours = Math.floor(diffMins / 60);
    const diffDays = Math.floor(diffHours / 24);

    if (diffMins < 60) return `${diffMins}m ago`;
    if (diffHours < 24) return `${diffHours}h ago`;
    return `${diffDays}d ago`;
  };

  const toggleCollapse = () => {
    setCollapsed(!collapsed);
  };

  return (
    <div className={`comment ${depth > 0 ? 'nested-comment' : ''}`} style={{ marginLeft: `${depth * 20}px` }}>
      <div className="comment-header" onClick={toggleCollapse}>
        <span className="comment-toggle">{collapsed ? '[+]' : '[−]'}</span>
        <span className="comment-author">{comment.by}</span>
        <span className="comment-time">{formatTime(comment.timeStamp)}</span>
      </div>

      {!collapsed && (
        <>
          <div 
            className="comment-text" 
            dangerouslySetInnerHTML={{ __html: comment.text }}
          />
          
          {comment.replies && comment.replies.length > 0 && (
            <div className="comment-replies">
              {comment.replies.map(reply => (
                <Comment key={reply.id} comment={reply} depth={depth + 1} />
              ))}
            </div>
          )}
        </>
      )}
    </div>
  );
};

export default Comment;
