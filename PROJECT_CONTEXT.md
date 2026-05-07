# Project Context - DailyNews API

> **Last Updated**: 2026-05-07
> **Status**: � In Active Development

---

## 🎯 What We're Building

**One-Line Summary**: "A simple and elegant ASP.NET MVP utility that displays the 30 most recent Hacker News stories with a React frontend"

**Core Purpose**:
- Provide a clean, focused interface for browsing recent Hacker News content
- Demonstrate Command Factory pattern for extensibility to other news APIs
- Create a simple demo-able application without Docker dependency

**Success Metrics**:
- [ ] Display 30 most recent HackerNews stories
- [ ] Click through to view full article and comments
- [ ] Refresh button to fetch latest stories
- [ ] Clean orange/black UI theme
- [ ] Runs locally on GitHub Codespaces
- [ ] Extensible architecture for additional API integrations

---

## 🏗️ Tech Stack

**Backend**:
- **Primary Language**: C#
- **Framework**: ASP.NET Core Web API (.NET 8)
- **Pattern**: Command Factory (for API extensibility)
- **HTTP Client**: HttpClient with IHttpClientFactory

**Frontend**:
- **Framework**: React 18+
- **Styling**: CSS Modules or Styled Components (Orange/Black theme)
- **HTTP Client**: Fetch API or Axios
- **Build Tool**: Vite (fast, modern)

**Database**: None (API proxy only, ephemeral data)
**Authentication**: None (public API)
**Hosting**: GitHub Codespaces (local development mode)

**Key Dependencies**:
- **Backend**: ASP.NET Core, Newtonsoft.Json or System.Text.Json
- **Frontend**: React, React Router (for navigation)
- **HackerNews API**: https://github.com/HackerNews/API (Firebase REST API)

---

## 📍 Current Phase

**Active Sprint/Milestone**: "Phase 1: MVP Foundation"

**What We're Building RIGHT NOW**:
- [ ] Set up ASP.NET Core Web API project structure
- [ ] Implement Command Factory pattern for API integrations
- [ ] Create HackerNews API client (fetch 30 recent stories)
- [ ] Set up React frontend with Vite
- [ ] Implement story list view with orange/black theme
- [ ] Add story detail view (article + comments)
- [ ] Add refresh functionality

**Blocked/Waiting On**:
- None currently

---

## 🗂️ Project Structure

```
DailyNews/
├── backend/                           # ASP.NET Core Web API
│   ├── Controllers/
│   │   └── NewsController.cs         # API endpoints for frontend
│   ├── Commands/                      # Command Factory Pattern
│   │   ├── INewsApiCommand.cs        # Command interface
│   │   ├── NewsCommandFactory.cs     # Factory for creating commands
│   │   └── HackerNewsCommand.cs      # HackerNews implementation
│   ├── Services/
│   │   └── HackerNewsService.cs      # HackerNews API client
│   ├── Models/
│   │   ├── Story.cs                  # Story DTO
│   │   └── Comment.cs                # Comment DTO
│   ├── Program.cs                     # Application entry point
│   └── appsettings.json              # Configuration
├── frontend/                          # React Application
│   ├── src/
│   │   ├── components/
│   │   │   ├── StoryList.jsx         # Display 30 stories
│   │   │   ├── StoryDetail.jsx       # Article + comments view
│   │   │   └── RefreshButton.jsx     # Refresh functionality
│   │   ├── services/
│   │   │   └── api.js                # Backend API client
│   │   ├── styles/
│   │   │   └── theme.css             # Orange/black theme
│   │   ├── App.jsx                    # Main app component
│   │   └── main.jsx                   # Entry point
│   ├── package.json
│   └── vite.config.js
├── PROJECT_CONTEXT.md                 # This file!
└── README.md                          # Setup instructions
```

**Active Files** (currently being worked on):
- Will be updated as we build

---

## 🎨 Architecture Overview

**API Style**: REST
**Architecture Pattern**: Command Factory Pattern + Layered Architecture

**Backend Flow**:
```
Frontend Request → NewsController → NewsCommandFactory → HackerNewsCommand
→ HackerNewsService → HackerNews API → Response
```

**Key Components**:
- **Controllers**: `NewsController` - Exposes endpoints for frontend
- **Command Factory**: `NewsCommandFactory` - Creates appropriate API command based on source
- **Commands**: `INewsApiCommand` implementations - Encapsulate API-specific logic
- **Services**: `HackerNewsService` - HTTP client for HackerNews API
- **Models**: DTOs for Stories and Comments

**External Integrations**:
- **HackerNews Firebase API** - Source of news stories and comments
  - Base URL: `https://hacker-news.firebaseio.com/v0/`
  - Endpoints: `/newstories.json`, `/item/{id}.json`

---

## 📋 Core Features & Endpoints

### Phase 1: MVP (HackerNews Integration)
**Backend API:**
- `GET /api/news/recent` - Fetch 30 most recent HackerNews stories
- `GET /api/news/story/{id}` - Get single story with full details
- `GET /api/news/comments/{storyId}` - Get comments for a story

**Frontend Routes:**
- `/` - Story list view (30 recent stories)
- `/story/:id` - Story detail view (article + comments)

### Phase 2: Additional APIs (Future)
- Extend Command Factory to support Reddit API
- Extend Command Factory to support Dev.to API
- Add API source selector in UI

### Phase 3: Enhancements (Future)
- Add caching to reduce API calls
- Add pagination for comments
- Add dark/light mode toggle

---

## 🔑 Key Decisions & Constraints

### Architecture Decision Records (ADRs)
1. **Command Factory Pattern**: Enables easy addition of new news API sources (Reddit, Dev.to, etc.) without modifying existing code
2. **No Docker/Database**: Lightweight MVP - runs directly on GitHub Codespaces without containerization. Ephemeral data only.
3. **React + Vite**: Fast dev experience, modern tooling, simple setup
4. **Orange/Black Theme**: Matches HackerNews branding, high contrast for readability

### Technical Constraints
- Must run on GitHub Codespaces without Docker
- No database - all data fetched fresh from HackerNews API
- Must handle HackerNews API rate limits gracefully
- Backend and frontend run as separate processes (API + dev server)

### Business Rules
- Display exactly 30 most recent stories
- Stories must be clickable to view full article and comments
- Refresh button fetches fresh data from HackerNews API
- No authentication or user accounts (public read-only access)

---

## 🧪 Testing Strategy

**Test Types**:
- [ ] Unit Tests - Backend: xUnit, Frontend: Vitest
- [ ] Integration Tests - Test HackerNews API integration
- [ ] Manual Testing - Verify UI/UX in browser

**Coverage Goal**: "Focus on Command Factory and API Service logic"

**How to Run Tests**:
```bash
# Backend tests
cd backend
dotnet test

# Frontend tests
cd frontend
npm test
```

---

## 🚀 Getting Started (Onboarding)

**Prerequisites**:
- .NET 8 SDK
- Node.js 20+ and npm
- GitHub Codespaces (or local environment)

**Setup Steps**:
```bash
# 1. Clone and navigate to project
cd DailyNews

# 2. Setup Backend
cd backend
dotnet restore
dotnet build
dotnet run  # Runs on https://localhost:5001 and http://localhost:5000

# 3. Setup Frontend (in new terminal)
cd frontend
npm install
npm run dev  # Runs on http://localhost:5173

# 4. Open browser to http://localhost:5173
```

**Environment Variables**:
```env
# Backend (appsettings.json or appsettings.Development.json)
ASPNETCORE_ENVIRONMENT=Development
AllowedOrigins=http://localhost:5173  # CORS for React dev server

# Frontend (.env)
VITE_API_BASE_URL=http://localhost:5000  # ASP.NET backend URL
```

---

## 🔗 Important Links & Resources

- **HackerNews API Docs**: https://github.com/HackerNews/API
- **Command Factory Pattern**: https://refactoring.guru/design-patterns/factory-method
- **React Router Docs**: https://reactrouter.com/
- **ASP.NET Core Docs**: https://learn.microsoft.com/en-us/aspnet/core/

---

## 💡 Context for AI/Development Sessions

**When starting a new session, share this info**:
1. "Building DailyNews - HackerNews viewer with ASP.NET + React"
2. Current Phase: MVP Foundation
3. Pattern: Command Factory for multi-API support

**Common Commands**:
```bash
# Backend
cd backend
dotnet build           # Build backend
dotnet run            # Run backend API
dotnet test           # Run backend tests

# Frontend
cd frontend
npm run dev           # Run dev server with hot reload
npm run build         # Production build
npm run preview       # Preview production build
```

**Code Style Guidelines**:
- **Backend**: Use async/await for all HTTP calls, follow C# naming conventions
- **Frontend**: Functional components with hooks, use arrow functions
- **Error Handling**: Always handle HackerNews API failures gracefully
- **Comments**: Document WHY, not WHAT (especially for Command Factory pattern)

---

## 📝 Change Log (High-Level)

| Date | Change | Impact |
|------|--------|--------|
| 2026-05-07 | Project initialized with PROJECT_CONTEXT.md | Foundation ready |

---

## 🆘 Troubleshooting & FAQs

**Q: CORS errors when calling backend from React?**
A: Ensure backend has CORS configured for `http://localhost:5173` in Program.cs

**Q: HackerNews API returns 404?**
A: Check that you're using the correct Firebase URL format: `https://hacker-news.firebaseio.com/v0/item/{id}.json`

**Q: How do I add another news API source?**
A: Create a new Command class implementing `INewsApiCommand`, register it in `NewsCommandFactory`

**Q: Port already in use?**
A: Backend: Change in `launchSettings.json` or use `dotnet run --urls http://localhost:5001`
   Frontend: Vite will auto-increment (5173 → 5174, etc.)

---

## 🎯 Next Steps (Immediate)

1. [ ] Create ASP.NET Core Web API project
2. [ ] Implement Command Factory pattern structure
3. [ ] Build HackerNews API service
4. [ ] Create React app with Vite
5. [ ] Implement story list component
6. [ ] Implement story detail component
7. [ ] Add orange/black styling
8. [ ] Test end-to-end flow
9. [ ] Document setup in README.md

