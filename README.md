# Raman-GPT

**AI-Powered Raman Spectroscopy System with Intelligent Automation**

Raman-GPT is a comprehensive system that combines a beautiful Gemini-style web interface with powerful AI agents to automate and optimize Raman spectroscopy workflows. Designed for the Olympus BX research microscope and RAONSpec spectrometer system.

![Raman-GPT Banner](https://img.shields.io/badge/Raman--GPT-v1.0-blue)
![Python](https://img.shields.io/badge/python-3.8+-blue.svg)
![React](https://img.shields.io/badge/react-18.2-blue.svg)
![License](https://img.shields.io/badge/license-MIT-green.svg)

## 🌟 Features

### 🎯 Core Functional Modules

#### 1. **Image-to-Raman Agent**
- Automatically detects regions of interest from microscopy images
- Deep learning-based segmentation for SERS hotspots, cells, and tissue structures
- Converts detected regions into precise stage coordinates
- Automated spectrum acquisition at selected positions

#### 2. **Auto-Focus & Z-Optimization Agent**
- Hybrid focus metric combining optical sharpness + Raman peak intensity
- Automated Z-stack scanning
- Real-time Z-drift compensation during long measurements
- Perfect focus maintenance for 2D/3D mapping

#### 3. **RAG Optimization Agent**
- Retrieval-Augmented Generation for parameter recommendations
- Indexed knowledge base of papers, manuals, and experimental notes
- Sample-specific optimization (cells, SERS substrates, tissue, polymers, graphene)
- Bayesian optimization with LLM reasoning for iterative refinement

#### 4. **LLM-Based Hardware Control Agent**
- Natural language commands for hardware control
- Examples:
  - *"Map this 10×10 μm region with 0.5 μm step size"*
  - *"Lower the laser power and re-acquire the spectrum"*
  - *"Move stage 50 microns to the right"*
- Intelligent command parsing and execution

#### 5. **Troubleshooting Agent**
- Interactive diagnostic wizard
- Root cause analysis with probability ranking
- Automated system status checks
- Step-by-step fix guides for common issues

### 🎨 Beautiful UI

- **Gemini-inspired design**: Clean, modern, minimalist interface
- **Fully responsive**: Works on mobile, tablet, and desktop
- **Accessibility first**: Keyboard navigation, ARIA labels, screen reader support
- **Real-time status**: Live system monitoring and feedback
- **Intuitive controls**: Natural language input with smart suggestions

## 📦 Tech Stack

### Frontend
- **React 18** with TypeScript
- **Vite** for blazing-fast development
- **Tailwind CSS** for styling
- **Lucide React** for icons

### Backend
- **FastAPI** for REST API
- **Python 3.8+** for agents
- **NumPy/OpenCV** for image processing
- **LangChain** for LLM integration
- **ChromaDB** for RAG vector storage

## 🚀 Quick Start

### Prerequisites

- Node.js 18+
- Python 3.8+
- npm or yarn

### Installation

1. **Clone the repository**

```bash
git clone https://github.com/yourusername/RamanGPT.git
cd RamanGPT
```

2. **Install frontend dependencies**

```bash
npm install
```

3. **Install backend dependencies**

```bash
cd backend
pip install -r requirements.txt
```

### Running the Application

1. **Start the backend server**

```bash
cd backend
python main.py
```

The API will be available at `http://localhost:8000`

2. **Start the frontend development server**

```bash
npm run dev
```

The UI will be available at `http://localhost:3000`

## 📁 Project Structure

```
RamanGPT/
├── backend/
│   ├── agents/                    # AI agent modules
│   │   ├── image_to_raman.py     # Image analysis & ROI detection
│   │   ├── autofocus.py          # Auto-focus optimization
│   │   ├── rag_optimizer.py      # Parameter optimization
│   │   ├── hardware_control.py   # Natural language hardware control
│   │   └── troubleshooting.py    # Diagnostic agent
│   ├── hardware/                  # Hardware interfaces
│   │   ├── dummy_camera.py       # Olympus BX camera interface
│   │   └── dummy_raonspec.py     # RAONSpec system interface
│   ├── main.py                    # FastAPI server
│   └── requirements.txt
├── src/
│   ├── components/                # React components
│   │   ├── Sidebar.tsx
│   │   ├── MainContent.tsx
│   │   ├── SearchBar.tsx
│   │   ├── ActionChips.tsx
│   │   ├── ModelSelector.tsx
│   │   ├── ToolsMenu.tsx
│   │   └── Banner.tsx
│   ├── App.tsx
│   ├── main.tsx
│   └── index.css
├── index.html
├── package.json
├── vite.config.ts
├── tailwind.config.ts
└── README.md
```

## 🎮 Usage Examples

### Image Analysis
```python
# Via natural language
"Analyze this microscopy image and detect SERS hotspots"

# Via API
POST /api/analyze-image
{
  "image_path": "path/to/image.png",
  "detection_mode": "sers_hotspots"
}
```

### Auto-Focus
```python
# Via natural language
"Run auto-focus at current position"

# Via API
POST /api/autofocus
{
  "initial_z": 0,
  "z_range": 100.0,
  "z_step": 5.0
}
```

### Parameter Optimization
```python
# Via natural language
"Optimize parameters for cell imaging"

# Via API
POST /api/optimize-parameters
{
  "sample_type": "cell",
  "purpose": "qualitative"
}
```

### Hardware Control
```python
# Natural language examples
"Map this 10×10 μm region with 0.5 μm steps"
"Move stage to X=100, Y=200"
"Set laser power to 10 mW"
"Acquire spectrum with 2 second exposure"
```

### Troubleshooting
```python
# Via natural language
"The signal is very weak, what should I check?"
"I'm getting a lot of noise in my spectra"
"The peaks are at wrong positions"
```

## 🔧 Hardware Integration

### Connecting Real Hardware

To connect to actual Olympus BX and RAONSpec hardware, replace the dummy implementations:

1. **Camera**: Replace `backend/hardware/dummy_camera.py` with your Olympus SDK wrapper
2. **RAONSpec**: Replace `backend/hardware/dummy_raonspec.py` with actual RAONSpec API calls

The agent modules automatically use the hardware interfaces through dependency injection.

## 🎯 Key Features in Detail

### Image-to-Raman Agent
- **Detection modes**: SERS hotspots, cells, tissue, auto
- **Deep learning ready**: Prepared for YOLO/U-Net integration
- **Coordinate conversion**: Pixel → stage coordinate transformation
- **Batch acquisition**: Automated multi-point measurements

### Auto-Focus Agent
- **Hybrid scoring**: Combines optical sharpness + Raman intensity
- **Z-stack acquisition**: Full 3D imaging capability
- **Drift compensation**: Long-term stability during mapping
- **Configurable parameters**: Adjustable range, step size, and mode

### RAG Optimizer
- **Knowledge base**: Pre-loaded with common sample types
- **Context-aware**: Recommendations based on purpose (qualitative/quantitative/mapping)
- **Iterative refinement**: Feedback loop for parameter tuning
- **Bayesian optimization**: Intelligent parameter space exploration

### Hardware Control
- **Natural language parsing**: Regex + LLM-based command interpretation
- **Multi-modal control**: Stage, laser, spectrometer, CCD
- **Command history**: Audit trail of all actions
- **Safety checks**: Prevents out-of-range parameters

### Troubleshooting
- **Comprehensive knowledge base**: 6 major issue categories
- **Probability ranking**: Most likely causes first
- **Automated checks**: System status verification
- **Diagnostic wizard**: Step-by-step guided troubleshooting

## ⌨️ Keyboard Shortcuts

- `/` - Focus search bar
- `Escape` - Close menus/modals
- `Tab` - Navigate between elements
- `Arrow keys` - Navigate menus
- `Enter` - Select/submit

## 🎨 Customization

### Color Scheme
Edit `tailwind.config.ts` to customize colors:

```typescript
colors: {
  'raman': {
    500: '#0096e6',  // Primary blue
    // ... other shades
  },
  'sers': {
    500: '#ff8f00',  // Accent orange
    // ... other shades
  }
}
```

### Adding New Sample Types
Edit `backend/agents/rag_optimizer.py`:

```python
"your_sample": {
    "description": "Your sample description",
    "typical_laser_power": 10.0,
    "typical_exposure": 1.5,
    # ... other parameters
}
```

## 🧪 Testing

```bash
# Frontend
npm run test

# Backend
cd backend
pytest
```

## 📖 API Documentation

Visit `http://localhost:8000/docs` for interactive API documentation (Swagger UI).

## 🤝 Contributing

Contributions are welcome! Please:

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## 📄 License

MIT License - see LICENSE file for details

## 👨‍💻 Authors

Built for advanced Raman spectroscopy research with AI-powered automation.

## 🐛 Known Issues

- Dummy hardware implementations (replace with real hardware APIs)
- RAG knowledge base needs expansion with actual literature
- Deep learning models for image segmentation not included (use pretrained models)

## 🗺️ Roadmap

- [ ] Integrate real Olympus BX SDK
- [ ] Integrate real RAONSpec API
- [ ] Add YOLO/U-Net models for image segmentation
- [ ] Expand RAG knowledge base with scientific papers
- [ ] Add spectrum visualization components
- [ ] Implement real-time mapping visualization
- [ ] Add user authentication
- [ ] Cloud deployment support
- [ ] Mobile app version

## 📞 Support

For questions, issues, or feature requests, please open an issue on GitHub.

---

**Built with ❤️ for the Raman spectroscopy community**

