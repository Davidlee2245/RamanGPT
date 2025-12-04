#!/bin/bash

# Raman-GPT Setup Script
# Automated setup for development environment

set -e

echo "🚀 Setting up Raman-GPT..."
echo ""

# Check for Node.js
if ! command -v node &> /dev/null; then
    echo "❌ Node.js not found. Please install Node.js 18+ first."
    exit 1
fi

echo "✅ Node.js $(node --version) found"

# Check for Python
if ! command -v python3 &> /dev/null; then
    echo "❌ Python3 not found. Please install Python 3.8+ first."
    exit 1
fi

echo "✅ Python $(python3 --version) found"
echo ""

# Install frontend dependencies
echo "📦 Installing frontend dependencies..."
npm install
echo "✅ Frontend dependencies installed"
echo ""

# Create Python virtual environment
echo "🐍 Creating Python virtual environment..."
cd backend
python3 -m venv venv
source venv/bin/activate

# Install backend dependencies
echo "📦 Installing backend dependencies..."
pip install --upgrade pip
pip install -r requirements.txt
echo "✅ Backend dependencies installed"
echo ""

cd ..

# Create directories if they don't exist
mkdir -p backend/data
mkdir -p backend/logs

echo "✨ Setup complete!"
echo ""
echo "To start the application:"
echo ""
echo "1. Start backend:"
echo "   cd backend"
echo "   source venv/bin/activate"
echo "   python main.py"
echo ""
echo "2. Start frontend (in another terminal):"
echo "   npm run dev"
echo ""
echo "Then open http://localhost:3000 in your browser"
echo ""
echo "🎉 Happy Raman spectroscopy! 🔬"

