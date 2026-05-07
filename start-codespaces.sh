#!/bin/bash

echo "🚀 Starting DailyNews in GitHub Codespaces..."
echo ""

# Start backend in background
echo "📦 Starting Backend API..."
cd backend
dotnet run &
BACKEND_PID=$!
cd ..

# Wait for backend to start
echo "⏳ Waiting for backend to initialize..."
sleep 5

# Start frontend
echo "⚛️  Starting React Frontend..."
cd frontend
npm run dev &
FRONTEND_PID=$!
cd ..

echo ""
echo "✅ DailyNews is starting up!"
echo ""
echo "Backend API: http://localhost:5000"
echo "Frontend:    http://localhost:5173"
echo ""
echo "GitHub Codespaces will automatically forward these ports."
echo "Click the notification to open your app in the browser!"
echo ""
echo "Press Ctrl+C to stop both servers."
echo ""

# Wait for user interrupt
trap "kill $BACKEND_PID $FRONTEND_PID 2>/dev/null; exit" INT TERM

wait
