# DailyNews - HackerNews Viewer

A simple and elegant ASP.NET + React application that displays the 30 most recent stories from Hacker News with a clean orange and black color scheme.

## 🎯 Features

- ✅ Display 30 most recent HackerNews stories
- ✅ Click stories to view full article and comments
- ✅ Refresh button to fetch latest stories
- ✅ Clean orange/black Hacker News-inspired theme
- ✅ Nested comment threads (collapsible)
- ✅ Command Factory pattern for easy API extensibility

## 🏗️ Architecture

**Backend**: ASP.NET Core Web API (.NET 10)
- Command Factory pattern for multi-API support
- HackerNews Firebase API integration
- RESTful API endpoints
- CORS configured for React frontend

**Frontend**: React 18 + Vite
- Modern React with hooks
- React Router for navigation
- Orange/black HackerNews theme
- Responsive design

## 📋 Prerequisites

- .NET 10 SDK
- Node.js 20+ and npm
- No Docker required!
- No database required!

## 🚀 Quick Start

### 1. Clone the Repository

```bash
cd DailyNews
```

### 2. Start the Backend

```bash
cd backend
dotnet restore
dotnet build
dotnet run
```

The backend API will run on:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`

### 3. Start the Frontend (in a new terminal)

```bash
cd frontend
npm install
npm run dev
```

The React app will run on: `http://localhost:5173`

### 4. Open Your Browser

Navigate to `http://localhost:5173` and start browsing Hacker News stories!

## 📁 Project Structure

```
DailyNews/
├── backend/                    # ASP.NET Core Web API
│   ├── Commands/              # Command Factory pattern
│   │   ├── INewsApiCommand.cs
│   │   ├── NewsCommandFactory.cs
│   │   └── HackerNewsCommand.cs
│   ├── Controllers/
│   │   └── NewsController.cs  # API endpoints
│   ├── Models/                # DTOs
│   │   ├── Story.cs
│   │   ├── Comment.cs
│   │   └── HNItem.cs
│   ├── Services/
│   │   └── HackerNewsService.cs
│   └── Program.cs             # App configuration
├── frontend/                   # React + Vite
│   ├── src/
│   │   ├── components/
│   │   │   ├── StoryList.jsx
│   │   │   ├── StoryDetail.jsx
│   │   │   └── Comment.jsx
│   │   ├── services/
│   │   │   └── api.js         # Backend API client
│   │   └── App.jsx            # Main app + routing
│   └── package.json
├── PROJECT_CONTEXT.md          # Project context for AI/dev
└── README.md                   # This file
```

## 🔌 API Endpoints

### Get Recent Stories
```
GET /api/news/recent?count=30&source=hackernews
```

### Get Single Story
```
GET /api/news/story/{id}?source=hackernews
```

### Get Comments
```
GET /api/news/comments/{storyId}?source=hackernews
```

### Get Available Sources
```
GET /api/news/sources
```

## 🎨 Color Scheme

- **Orange**: `#ff6600` (HackerNews signature color)
- **Black**: `#000000`
- **Background**: `#f6f6ef` (Light beige)
- **Gray**: `#828282` (Meta information)

## 🔧 Configuration

### Backend

Port configuration is in `backend/Properties/launchSettings.json`:
```json
{
  "applicationUrl": "http://localhost:5000;https://localhost:5001"
}
```

CORS is configured in `backend/Program.cs` to allow:
- `http://localhost:5173`
- `http://localhost:5174`  
- `http://localhost:3000`

### Frontend

API base URL is configured in `frontend/.env`:
```
VITE_API_BASE_URL=http://localhost:5000
```

## 🧩 Extending to Other APIs

The Command Factory pattern makes it easy to add new news sources:

1. Create a new command class implementing `INewsApiCommand`
2. Register it in `NewsCommandFactory`
3. No changes needed to controllers or frontend!

Example:
```csharp
// Future: RedditCommand.cs
public class RedditCommand : INewsApiCommand { ... }

// Register in NewsCommandFactory
RegisterCommand("reddit", typeof(RedditCommand));
```

## 🆘 Troubleshooting

**CORS errors?**
- Ensure backend is running on `http://localhost:5000`
- Check CORS configuration in `Program.cs`

**Port already in use?**
- Backend: Change port in `launchSettings.json`
- Frontend: Vite will auto-increment (5173 → 5174)

**Can't fetch stories?**
- Check that backend is running
- Verify HackerNews API is accessible: https://hacker-news.firebaseio.com/v0/newstories.json

## 📝 License

MIT License - Free to use and modify!

## 👨‍💻 Built With

- ASP.NET Core 10
- React 18
- Vite
- React Router
- HackerNews Firebase API (no auth required!)
