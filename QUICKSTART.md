# Raman-GPT Quick Start Guide

Welcome to Raman-GPT! This guide will get you up and running in minutes.

## Prerequisites

- **Node.js** 18+ ([Download](https://nodejs.org/))
- **Python** 3.8+ ([Download](https://www.python.org/))
- **Git** (optional, for cloning)

## 🚀 Installation

### Option 1: Automated Setup (Recommended)

```bash
# Make setup script executable
chmod +x setup.sh

# Run setup
./setup.sh
```

This will:
- ✅ Check for Node.js and Python
- ✅ Install frontend dependencies
- ✅ Create Python virtual environment
- ✅ Install backend dependencies

### Option 2: Manual Setup

**Frontend:**
```bash
npm install
```

**Backend:**
```bash
cd backend
python3 -m venv venv
source venv/bin/activate  # On Windows: venv\Scripts\activate
pip install -r requirements.txt
cd ..
```

## 🎮 Running the Application

### Quick Start (Both servers)

```bash
# Make start script executable
chmod +x start.sh stop.sh

# Start both servers
./start.sh

# To stop:
./stop.sh
```

### Manual Start (Separate terminals)

**Terminal 1 - Backend:**
```bash
cd backend
source venv/bin/activate  # On Windows: venv\Scripts\activate
python main.py
```

**Terminal 2 - Frontend:**
```bash
npm run dev
```

## 🌐 Access the Application

- **Web UI:** http://localhost:3000
- **API:** http://localhost:8000
- **API Docs:** http://localhost:8000/docs (Interactive Swagger UI)

## 🎯 First Steps

### 1. Try Natural Language Commands

Open the web UI and try these commands in the search bar:

**Image Analysis:**
```
Analyze this microscopy image and detect SERS hotspots
```

**Auto-Focus:**
```
Run auto-focus at current position
```

**Parameter Optimization:**
```
Optimize parameters for cell imaging
```

**Hardware Control:**
```
Map this 10×10 μm region with 0.5 μm steps
Move stage to X=100, Y=200
Set laser power to 10 mW
```

**Troubleshooting:**
```
The signal is very weak, what should I check?
```

### 2. Use the Agents

Click on the **wrench icon** in the search bar to access specific agents:

- 🎥 **Image-to-Raman** - Analyze microscopy images
- 🔍 **Auto-Focus** - Z-optimization
- ✨ **RAG Optimizer** - Parameter recommendations
- 💻 **Hardware Control** - Natural language commands
- 🔧 **Troubleshooting** - Diagnostic assistant

### 3. Explore the API

Visit http://localhost:8000/docs to explore the REST API:

- Try sample API calls
- View request/response schemas
- Test endpoints interactively

## 📚 Common Commands

### Image Analysis
```bash
# Via API
curl -X POST "http://localhost:8000/api/analyze-image" \
  -H "Content-Type: application/json" \
  -d '{
    "image_path": "path/to/image.png",
    "detection_mode": "sers_hotspots"
  }'
```

### Auto-Focus
```bash
curl -X POST "http://localhost:8000/api/autofocus" \
  -H "Content-Type: application/json" \
  -d '{
    "initial_z": 0,
    "z_range": 100.0,
    "z_step": 5.0
  }'
```

### Parameter Optimization
```bash
curl -X POST "http://localhost:8000/api/optimize-parameters" \
  -H "Content-Type: application/json" \
  -d '{
    "sample_type": "cell",
    "purpose": "qualitative"
  }'
```

### Hardware Command
```bash
curl -X POST "http://localhost:8000/api/hardware-command" \
  -H "Content-Type: application/json" \
  -d '{
    "command": "Map this 10×10 μm region with 0.5 μm steps"
  }'
```

## 🔧 Configuration

### Environment Variables

Create a `.env` file in the project root:

```env
# OpenAI API (for LLM features)
OPENAI_API_KEY=your_api_key_here

# Backend
BACKEND_HOST=0.0.0.0
BACKEND_PORT=8000

# Frontend
VITE_API_URL=http://localhost:8000
```

### Hardware Configuration

To connect real hardware, replace the dummy implementations:

1. **Camera:** Edit `backend/hardware/dummy_camera.py`
2. **RAONSpec:** Edit `backend/hardware/dummy_raonspec.py`

## 🎨 Customization

### Change Colors

Edit `tailwind.config.ts`:

```typescript
colors: {
  'raman': {
    500: '#YOUR_COLOR',  // Primary color
  }
}
```

### Add Sample Types

Edit `backend/agents/rag_optimizer.py` to add new sample types to the knowledge base.

## 🐛 Troubleshooting

### Port Already in Use

If port 3000 or 8000 is in use:

```bash
# Frontend - change port in package.json
"dev": "vite --port 3001"

# Backend - change port in backend/main.py
uvicorn.run("main:app", port=8001)
```

### Module Not Found

Make sure virtual environment is activated:

```bash
cd backend
source venv/bin/activate  # or venv\Scripts\activate on Windows
```

### Dependencies Issues

Update dependencies:

```bash
# Frontend
npm update

# Backend
pip install --upgrade -r requirements.txt
```

## 📖 Next Steps

- Read the full [README.md](README.md)
- Check out the [API Documentation](http://localhost:8000/docs)
- Explore agent implementations in `backend/agents/`
- Customize the UI in `src/components/`

## 💡 Tips

1. **Use keyboard shortcuts:** Press `/` to focus the search bar
2. **Explore suggestions:** Click in the search bar to see example commands
3. **Check system status:** Look at the top-right indicator for system status
4. **View recent chats:** Use the sidebar to access previous sessions
5. **Try different agents:** Each agent specializes in different tasks

## 🎓 Example Workflow

Here's a complete workflow:

1. **Start the system**
   ```bash
   ./start.sh
   ```

2. **Analyze an image**
   ```
   Analyze this microscopy image and detect SERS hotspots
   ```

3. **Optimize focus**
   ```
   Run auto-focus at current position
   ```

4. **Get parameter recommendations**
   ```
   Optimize parameters for SERS substrate
   ```

5. **Run a mapping scan**
   ```
   Map this 10×10 μm region with 1 μm steps
   ```

6. **Troubleshoot if needed**
   ```
   The signal is weak, what should I check?
   ```

## 🆘 Get Help

- **Documentation:** See [README.md](README.md)
- **API Docs:** http://localhost:8000/docs
- **Issues:** Open an issue on GitHub
- **Logs:** Check `backend.log` and `frontend.log`

---

**Ready to revolutionize your Raman spectroscopy? Let's go! 🚀🔬**

