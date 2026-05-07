# 🚀 START HERE - DailyNews Quick Launch Guide

## ✅ Your Project is Ready!

Everything has been built! Here's how to run your DailyNews HackerNews viewer.

## 🎯 What You Have

- ✅ **Backend**: ASP.NET Core 10 Web API with Command Factory pattern
- ✅ **Frontend**: React 18 + Vite with orange/black theme
- ✅ **No setup needed**: HackerNews API requires no authentication!

---

## 📝 Step-by-Step Launch Instructions

### Terminal 1: Start the Backend

1. Open a terminal
2. Run these commands:

```bash
cd backend
dotnet run
```

You should see:
```
Now listening on: http://localhost:5000
Now listening on: https://localhost:5001
```

**Keep this terminal running!** ✅

---

### Terminal 2: Start the Frontend

1. Open a **NEW** terminal
2. Run these commands:

```bash
cd frontend
npm run dev
```

You should see:
```
  VITE v6.x.x  ready in xxx ms

  ➜  Local:   http://localhost:5173/
```

**Keep this terminal running!** ✅

---

### 3. Open Your Browser

Navigate to: **http://localhost:5173**

You should see:
- **Header**: Orange bar with "Hacker News" title and "Refresh" button
- **Story List**: 30 most recent HackerNews stories
- **Click any story**: View full article and comments
- **Click "Refresh"**: Fetch the latest stories

---

## 🎨 Features to Test

### ✅ Story List View (Home Page)
- [ ] See 30 stories with titles, scores, authors
- [ ] Click external links to open articles
- [ ] See story metadata (score, author, time, comment count)
- [ ] Click "Refresh" button to reload stories

### ✅ Story Detail View  
- [ ] Click a story's comment count
- [ ] See full story details
- [ ] View nested comments (with collapsible threads)
- [ ] Click comment toggle `[−]` to collapse/expand
- [ ] Click "← Back to stories" to return home

### ✅ Orange/Black Theme
- [ ] Orange header (#ff6600)
- [ ] Black text on beige background (#f6f6ef)
- [ ] Hover effects on links

---

## 🔧 Troubleshooting

### Backend won't start?
```bash
# Check if port 5000 is in use
# Try running on different port:
cd backend
dotnet run --urls http://localhost:5001
```

### Frontend won't start?
```bash
# Make sure you ran npm install
cd frontend
npm install
npm run dev
```

### Can't see stories?
1. Check backend is running (Terminal 1)
2. Check for errors in browser console (F12)
3. Verify backend URL in `frontend/.env` is `http://localhost:5000`

### CORS errors?
- Make sure backend is running on port 5000
- Frontend should automatically connect via `.env` file

---

## 📁 Quick Reference

**Backend API Endpoints:**
- `GET http://localhost:5000/api/news/recent` - Get 30 stories
- `GET http://localhost:5000/api/news/story/{id}` - Get single story
- `GET http://localhost:5000/api/news/comments/{id}` - Get comments
- `GET http://localhost:5000/api/news/sources` - List available sources

**Test backend directly:**
```bash
curl http://localhost:5000/api/news/recent?count=5
```

---

## 🎉 You're All Set!

The app is now running locally. Enjoy browsing Hacker News with your clean, elegant interface!

### Next Steps (Optional):
- Extend to support Reddit or Dev.to using the Command Factory pattern
- Add caching to reduce API calls
- Deploy to Azure or GitHub Pages
- Add more UI features (pagination, search, favorites)

---

## 📖 Need More Help?

- See **README.md** for full documentation
- See **PROJECT_CONTEXT.md** for architecture details
- All code has comments explaining the Command Factory pattern
