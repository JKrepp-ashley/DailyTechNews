# 🚀 Running DailyNews in GitHub Codespaces

This project is configured to run seamlessly in GitHub Codespaces!

## Quick Start in Codespaces

### 1. Create a Codespace

1. Go to your GitHub repository
2. Click the green **Code** button
3. Click **Codespaces** tab
4. Click **Create codespace on main**

GitHub will automatically:
- Install .NET 10 SDK
- Install Node.js 20
- Restore backend dependencies
- Install frontend dependencies
- Forward ports 5000 (backend) and 5173 (frontend)

### 2. Start the Backend (Terminal 1)

Once the Codespace is ready:

```bash
cd backend
dotnet run
```

You'll see:
```
Now listening on: http://localhost:5000
```

### 3. Start the Frontend (Terminal 2)

Open a **new terminal** (click the + icon):

```bash
cd frontend
npm run dev
```

You'll see:
```
➜  Local:   http://localhost:5173/
```

### 4. Open the App

GitHub Codespaces will automatically forward the ports. You'll see a notification:

**"Your application running on port 5173 is available"**

Click **Open in Browser** 🎉

---

## Sharing Your App

### Option 1: Make Ports Public (Quick Demo)

1. In Codespaces, open the **PORTS** tab (bottom panel)
2. Right-click on port **5173** (React Frontend)
3. Select **Port Visibility** → **Public**
4. Copy the forwarded URL (looks like: `https://your-codespace-name-5173.preview.app.github.dev`)
5. Share that URL with anyone!

**Important:** Also make port **5000** (Backend) public so the frontend can call it.

### Option 2: Invite Collaborators

1. Go to your GitHub repository
2. Click **Settings** → **Collaborators**
3. Add people who can access your Codespace

### Option 3: Deploy to Production

For a permanent public URL:
- **Frontend**: Deploy to Vercel, Netlify, or GitHub Pages
- **Backend**: Deploy to Azure App Service, AWS, or Railway

---

## Environment Variables for Codespaces

The frontend automatically uses `http://localhost:5000` for the backend API.

If you need to change this in Codespaces:

```bash
cd frontend
echo "VITE_API_BASE_URL=https://your-backend-url" > .env
npm run dev
```

---

## Troubleshooting in Codespaces

### Backend won't start?

```bash
# Check .NET is installed
dotnet --version

# Should show: 10.0.x
```

### Frontend won't start?

```bash
# Check Node.js is installed
node --version

# Should show: v20.x
```

### Can't access the app?

1. Check **PORTS** tab (bottom panel)
2. Ensure ports 5000 and 5173 are **green** (running)
3. Make sure both are set to **Public** visibility
4. Click the 🌐 globe icon next to port 5173

### CORS errors?

The backend is configured to allow requests from Codespaces URLs. If you see CORS errors, update `backend/Program.cs`:

```csharp
policy.WithOrigins(
    "http://localhost:5173",
    "https://*.preview.app.github.dev"  // Add this for Codespaces
)
```

---

## Codespace Tips

### Multiple Terminals
- Press **Ctrl+`** to open terminal
- Click **+** to create new terminal
- Use split view for backend + frontend side-by-side

### Auto-Save
- File → Auto Save (enabled by default in Codespaces)

### Stop Codespace
- When done, click **Codespaces** menu (bottom left)
- Select **Stop Current Codespace**
- This saves your free hours!

---

## Cost & Limits

**Free Tier:**
- 120 core hours/month
- 15 GB storage
- Perfect for demos and development!

**This project uses:**
- ~2 cores = 60 hours of runtime/month (plenty!)

---

## Next Steps

Once running in Codespaces:
1. ✅ Make ports public
2. ✅ Share the URL
3. ✅ Demo to anyone, anywhere!
4. 🚀 Deploy to production when ready

Enjoy your cloud-based development environment! ☁️
