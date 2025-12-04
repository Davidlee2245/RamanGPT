# Raman-GPT Project Overview

## 📋 Project Summary

Raman-GPT is a complete AI-powered Raman spectroscopy system featuring:

- **Beautiful Gemini-style web interface** (React + TypeScript + Tailwind)
- **5 intelligent AI agents** for automation and optimization
- **Dummy hardware APIs** for development (easily replaceable with real hardware)
- **Natural language control** for complex operations
- **Comprehensive troubleshooting** system

## 🏗️ Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    Frontend (React + TS)                     │
│  ┌─────────┬─────────┬──────────┬──────────┬─────────────┐ │
│  │ Search  │ Action  │  Model   │  Tools   │   Sidebar   │ │
│  │  Bar    │ Chips   │ Selector │   Menu   │             │ │
│  └─────────┴─────────┴──────────┴──────────┴─────────────┘ │
└──────────────────────────┬──────────────────────────────────┘
                           │ REST API
┌──────────────────────────┴──────────────────────────────────┐
│                   Backend (FastAPI + Python)                 │
│  ┌──────────────────────────────────────────────────────┐  │
│  │              Agent Router & Orchestrator              │  │
│  └──────┬────────┬─────────┬─────────┬──────────┬───────┘  │
│         │        │         │         │          │           │
│  ┌──────▼───┐ ┌─▼──────┐ ┌▼────────┐ ┌▼────────┐ ┌▼───────┐│
│  │ Image-to │ │ Auto   │ │   RAG   │ │ Hardware│ │Trouble ││
│  │  Raman   │ │ Focus  │ │Optimizer│ │ Control │ │shooting││
│  └──────────┘ └────────┘ └─────────┘ └─────────┘ └────────┘│
│                            │                                 │
│  ┌─────────────────────────┴─────────────────────────────┐ │
│  │           Hardware Abstraction Layer                   │ │
│  │  ┌─────────────────┐  ┌──────────────────────────┐   │ │
│  │  │ Olympus Camera  │  │   RAONSpec System        │   │ │
│  │  │   (Dummy API)   │  │  Stage│CCD│Spectrometer  │   │ │
│  │  └─────────────────┘  └──────────────────────────┘   │ │
│  └───────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────┘
```

## 📁 Complete File Structure

```
RamanGPT/
│
├── 🎨 Frontend (React + TypeScript + Vite)
│   ├── src/
│   │   ├── components/
│   │   │   ├── Sidebar.tsx              # Left navigation panel
│   │   │   ├── MainContent.tsx          # Central content area
│   │   │   ├── SearchBar.tsx            # Main input with suggestions
│   │   │   ├── ActionChips.tsx          # Quick action buttons
│   │   │   ├── ModelSelector.tsx        # LLM model selection
│   │   │   ├── ToolsMenu.tsx            # Agent selection menu
│   │   │   ├── RecentItem.tsx           # Chat history item
│   │   │   ├── Chip.tsx                 # Reusable button component
│   │   │   ├── IconButton.tsx           # Reusable icon button
│   │   │   └── Banner.tsx               # Promotional banner
│   │   ├── App.tsx                      # Main app component
│   │   ├── main.tsx                     # Entry point
│   │   └── index.css                    # Global styles
│   ├── index.html                       # HTML template
│   ├── package.json                     # Dependencies
│   ├── vite.config.ts                   # Vite configuration
│   ├── tsconfig.json                    # TypeScript config
│   └── tailwind.config.ts               # Tailwind config
│
├── 🐍 Backend (FastAPI + Python)
│   ├── agents/
│   │   ├── __init__.py                  # Agent exports
│   │   ├── image_to_raman.py           # 🎥 ROI detection & analysis
│   │   ├── autofocus.py                # 🔍 Z-optimization
│   │   ├── rag_optimizer.py            # ✨ Parameter recommendations
│   │   ├── hardware_control.py         # 💻 NL command parser
│   │   └── troubleshooting.py          # 🔧 Diagnostic system
│   ├── hardware/
│   │   ├── __init__.py                  # Hardware exports
│   │   ├── dummy_camera.py             # Olympus BX camera simulator
│   │   └── dummy_raonspec.py           # RAONSpec system simulator
│   ├── main.py                          # FastAPI server & routes
│   └── requirements.txt                 # Python dependencies
│
├── 📚 Documentation
│   ├── README.md                        # Main documentation
│   ├── QUICKSTART.md                    # Quick start guide
│   └── PROJECT_OVERVIEW.md              # This file
│
├── 🔧 Scripts
│   ├── setup.sh                         # Automated setup
│   ├── start.sh                         # Start both servers
│   ├── stop.sh                          # Stop servers
│   └── backend/demo.py                  # Comprehensive demo
│
└── 📝 Configuration
    ├── .gitignore                       # Git ignore rules
    ├── postcss.config.js                # PostCSS config
    └── .env (create this)               # Environment variables
```

## 🎯 Core Modules

### 1. Image-to-Raman Agent (`agents/image_to_raman.py`)

**Purpose:** Automated ROI detection and spectrum acquisition

**Key Features:**
- Deep learning-ready architecture (YOLO/U-Net compatible)
- Multiple detection modes: SERS hotspots, cells, tissue
- Pixel-to-stage coordinate conversion
- Batch spectrum acquisition

**Example Usage:**
```python
agent = ImageToRamanAgent()
result = await agent.analyze_current_image(mode="sers_hotspots")
spectra = await agent.acquire_at_rois(result['rois'])
```

### 2. Auto-Focus Agent (`agents/autofocus.py`)

**Purpose:** Automated focus optimization using hybrid metrics

**Key Features:**
- Optical sharpness (Laplacian variance)
- Raman peak intensity
- Hybrid scoring (weighted combination)
- Z-stack acquisition
- Drift compensation

**Example Usage:**
```python
agent = AutoFocusAgent()
result = await agent.optimize_focus(
    initial_z=0, z_range=100.0, z_step=5.0, mode="hybrid"
)
```

### 3. RAG Optimization Agent (`agents/rag_optimizer.py`)

**Purpose:** Intelligent parameter recommendations using RAG

**Key Features:**
- Knowledge base of sample types (cell, SERS, tissue, polymer, graphene)
- Purpose-specific optimization (qualitative/quantitative/mapping)
- Reasoning generation (literature-based)
- Bayesian optimization loop
- Iterative parameter refinement

**Example Usage:**
```python
agent = RAGOptimizerAgent()
result = await agent.recommend_parameters(
    sample_type="cell", purpose="quantitative"
)
```

### 4. Hardware Control Agent (`agents/hardware_control.py`)

**Purpose:** Natural language to API command translation

**Key Features:**
- Regex-based command parsing
- Multi-modal control (stage, laser, spectrometer, CCD)
- Command history tracking
- Safety checks

**Supported Commands:**
- Stage: *"Move to X=100, Y=200"* | *"Move 50 μm right"*
- Laser: *"Set laser power to 10 mW"* | *"Turn laser on"*
- Acquisition: *"Acquire with 2s exposure"*
- Mapping: *"Map 10×10 μm with 1 μm steps"*

**Example Usage:**
```python
agent = HardwareControlAgent()
result = await agent.process_command("Map this 10×10 μm region")
```

### 5. Troubleshooting Agent (`agents/troubleshooting.py`)

**Purpose:** Intelligent diagnostic and problem-solving

**Key Features:**
- 6 major issue categories:
  - Weak signal
  - CCD noise
  - Peak position incorrect
  - Saturation
  - No signal
  - Focus problems
- Probability-ranked causes
- Automated system checks
- Step-by-step fixes
- Diagnostic wizard

**Example Usage:**
```python
agent = TroubleshootingAgent()
result = await agent.diagnose("The signal is very weak")
```

## 🔌 Hardware Abstraction

### Dummy Camera API (`hardware/dummy_camera.py`)

**Simulates:** Olympus BX research microscope camera

**Features:**
- Realistic image generation (cells, SERS hotspots)
- Configurable exposure and gain
- 2048×2048 resolution simulation

**To Replace:** Implement `DummyOlympusCamera` interface with actual SDK

### Dummy RAONSpec API (`hardware/dummy_raonspec.py`)

**Simulates:** Complete RAONSpec system

**Components:**
- `DummyRAONSpecStage` - XYZ motorized stage
- `DummyRAONSpecCCD` - CCD detector with cooling
- `DummyRAONSpecSpectrometer` - Raman spectrometer
- `DummyRAONSpecSystem` - System orchestrator

**Features:**
- Realistic Raman spectra generation
- Temperature control simulation
- 2D/3D mapping support
- Multiple grating options (600/1200/1800 gr/mm)

**To Replace:** Implement interfaces with actual RAONSpec API

## 🎨 UI Components

### Design Philosophy
- **Gemini-inspired**: Clean, minimalist, modern
- **Color scheme**: Blue (Raman) + Orange (SERS) + Teal accents
- **Accessibility**: WCAG 2.1 AA compliant
- **Responsive**: Mobile-first design

### Key Components

1. **Sidebar** - Navigation + recent chats
2. **SearchBar** - Main input with autocomplete
3. **MainContent** - Feature showcase
4. **ActionChips** - Quick actions
5. **ModelSelector** - LLM selection
6. **ToolsMenu** - Agent picker
7. **Banner** - Notifications

## 🚀 Getting Started

### Quick Start (3 commands)

```bash
./setup.sh      # Install dependencies
./start.sh      # Start servers
# Open http://localhost:3000
```

### Manual Start

**Terminal 1 - Backend:**
```bash
cd backend
python3 -m venv venv
source venv/bin/activate
pip install -r requirements.txt
python main.py
```

**Terminal 2 - Frontend:**
```bash
npm install
npm run dev
```

## 📡 API Endpoints

### Chat & Routing
- `POST /api/chat` - Main chat endpoint (auto-routes to agents)

### Specific Agents
- `POST /api/analyze-image` - Image-to-Raman agent
- `POST /api/autofocus` - Auto-focus agent
- `POST /api/optimize-parameters` - RAG optimizer
- `POST /api/hardware-command` - Hardware control
- `GET /api/troubleshoot?issue=...` - Troubleshooting

### System
- `GET /api/status` - System status
- `GET /` - API info

**API Docs:** http://localhost:8000/docs (Swagger UI)

## 🧪 Testing & Demo

Run comprehensive demonstration:

```bash
cd backend
source venv/bin/activate
python demo.py
```

This demonstrates:
- All 5 agents individually
- Complete workflow with agents working together
- Realistic usage scenarios

## 🔧 Customization

### Adding New Sample Types

Edit `backend/agents/rag_optimizer.py`:

```python
"your_sample": {
    "description": "Description",
    "typical_laser_power": 10.0,
    "typical_exposure": 1.5,
    "typical_accumulations": 5,
    "recommended_grating": GratingType.GR_1200,
    "key_peaks": [1000, 1500, 2000],
    "notes": "Special considerations"
}
```

### Changing Colors

Edit `tailwind.config.ts`:

```typescript
colors: {
  'raman': { 500: '#YOUR_COLOR' },
  'sers': { 500: '#YOUR_COLOR' }
}
```

### Connecting Real Hardware

1. Replace `backend/hardware/dummy_camera.py` with Olympus SDK wrapper
2. Replace `backend/hardware/dummy_raonspec.py` with RAONSpec API
3. Keep the same interface/method signatures
4. Agents will automatically use real hardware

## 📊 Technology Stack

| Layer | Technology | Purpose |
|-------|-----------|---------|
| Frontend | React 18 + TypeScript | UI framework |
| Build Tool | Vite | Fast development |
| Styling | Tailwind CSS | Utility-first styling |
| Icons | Lucide React | Icon library |
| Backend | FastAPI | REST API server |
| Language | Python 3.8+ | Backend logic |
| Computer Vision | OpenCV + NumPy | Image processing |
| Deep Learning | PyTorch (ready) | Model inference |
| LLM Integration | LangChain | RAG & reasoning |
| Vector DB | ChromaDB | Knowledge retrieval |

## 🎓 Learning Resources

### For Frontend Development
- React: https://react.dev/
- TypeScript: https://www.typescriptlang.org/
- Tailwind CSS: https://tailwindcss.com/

### For Backend Development
- FastAPI: https://fastapi.tiangolo.com/
- Python asyncio: https://docs.python.org/3/library/asyncio.html
- OpenCV: https://opencv.org/

### For AI/ML Integration
- LangChain: https://python.langchain.com/
- ChromaDB: https://www.trychroma.com/
- PyTorch: https://pytorch.org/

## 🐛 Common Issues & Solutions

### Issue: Port already in use
**Solution:** Change ports in `vite.config.ts` (frontend) or `main.py` (backend)

### Issue: Module not found
**Solution:** Activate virtual environment: `source backend/venv/bin/activate`

### Issue: CORS errors
**Solution:** Check CORS middleware in `backend/main.py`

### Issue: Slow image processing
**Solution:** Dummy implementation is intentionally realistic; real hardware will vary

## 🎯 Future Enhancements

### Priority 1 (Core Features)
- [ ] Real hardware integration (Olympus + RAONSpec)
- [ ] Deep learning models (YOLO for detection)
- [ ] Expand RAG knowledge base with papers
- [ ] Real-time spectrum visualization

### Priority 2 (UX Improvements)
- [ ] Live video feed from microscope
- [ ] Interactive mapping visualization
- [ ] Spectrum comparison tools
- [ ] Export/import configurations

### Priority 3 (Advanced Features)
- [ ] Multi-user support
- [ ] Cloud deployment
- [ ] Mobile app
- [ ] Advanced analytics dashboard
- [ ] Integration with LIMS

## 📈 Performance Considerations

### Frontend
- Lazy loading for images
- Debounced search input
- Memoized components
- Virtual scrolling for large lists

### Backend
- Async/await for I/O operations
- Connection pooling
- Result caching
- Background task queue

### Hardware
- Non-blocking acquisition
- Parallel stage movement + acquisition
- Smart polling intervals
- Efficient data transfer

## 🔐 Security Notes

### Development Environment
- No authentication required (demo purposes)
- CORS open to localhost

### Production Deployment
- Add authentication middleware
- Configure CORS properly
- Use HTTPS
- Sanitize user inputs
- Rate limiting
- API key management

## 📄 License

MIT License - Free for research and commercial use

## 🤝 Contributing

1. Fork the repository
2. Create feature branch: `git checkout -b feature/amazing-feature`
3. Commit changes: `git commit -m 'Add amazing feature'`
4. Push to branch: `git push origin feature/amazing-feature`
5. Open Pull Request

## 👏 Acknowledgments

- Inspired by Google Gemini's beautiful UI
- Built for the Raman spectroscopy research community
- Designed for ease of use and extensibility

---

**Ready to revolutionize your Raman spectroscopy workflow? Start exploring! 🚀🔬**

