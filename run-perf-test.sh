#!/bin/zsh

# Check if k6 is installed
if ! command -v k6 &> /dev/null; then
  echo "K6 not found. Installing..."
  if [[ "$OSTYPE" == "darwin"* ]]; then
    brew install k6
  else
    echo "Please install k6 manually for your OS."
    exit 1
  fi
else
  echo "K6 is already installed."
fi

# Run the dotnet API in the background
cd MostBorrowedBookApi || exit 1
dotnet run &
API_PID=$!
cd ..

# Wait for the API to start
sleep 5

echo "Running K6 test..."
k6 run k6-mostborrowedbook.js

# Kill the API process
echo "Stopping API..."
kill $API_PID
