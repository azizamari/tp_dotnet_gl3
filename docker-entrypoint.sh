#!/bin/bash
set -e

echo "Starting HR Management System API..."

# Wait a moment for any file system operations
sleep 2

# Run database migrations
echo "Running database migrations..."
dotnet ef database update --project /app/HRManagementSystem.Infrastructure.dll --startup-project /app/HRManagementSystem.API.dll --no-build || true

# Start the application
echo "Starting application..."
exec dotnet HRManagementSystem.API.dll
