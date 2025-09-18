#!/bin/bash

# Start API in background
echo "Starting API on http://localhost:5000..."
dotnet run --project src/AccountsReceivable.Api &
API_PID=$!

# Start Web in background
echo "Starting Web on http://localhost:5001..."
dotnet run --project src/AccountsReceivable.Web &
WEB_PID=$!

echo "Both services are running. Press Ctrl+C to stop."
echo "API PID: $API_PID"
echo "Web PID: $WEB_PID"

# Wait for Ctrl+C
trap "kill $API_PID $WEB_PID; exit" INT
wait