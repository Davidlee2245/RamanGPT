# Raman-GPT Agent Panels Guide

## 🎉 What's New

You now have **5 fully interactive agent panels** that slide in from the right when you click the action buttons!

## 🎮 How to Use

### Opening Agent Panels

Click any of the 5 action buttons on the homepage:

1. **Analyze Image** → Opens Image-to-Raman Panel
2. **Optimize Parameters** → Opens RAG Optimization Panel
3. **Create Map** → Opens Hardware Control Panel
4. **Auto-Focus** → Opens Auto-Focus Panel
5. **Troubleshoot** → Opens Troubleshooting Panel

### Closing Panels

- Click the **X** button in the top-right
- Click the **dark backdrop** outside the panel
- Press **Escape** key

## 📋 Agent Panel Features

### 1. Image-to-Raman Agent 🎥

**What it does:**
- Captures microscopy images
- Detects ROIs (SERS hotspots, cells, tissue)
- Converts to stage coordinates
- Acquires spectra at detected positions

**How to use:**
1. Select detection mode (SERS hotspots, cells, tissue, auto)
2. Optionally upload an image
3. Click "Capture & Analyze"
4. View detected ROIs with positions and confidence scores
5. Click "Acquire Spectra at ROIs" to measure

**API Endpoint:** `POST /api/chat` with `agent: 'image-raman'`

---

### 2. Auto-Focus Agent 🔍

**What it does:**
- Optimizes Z-position using hybrid optical + Raman metrics
- Runs Z-stack scans
- Finds perfect focus automatically

**How to use:**
1. Select focus mode (Hybrid, Optical, or Raman)
2. Adjust Z-range slider (20-500 μm)
3. Adjust Z-step slider (1-20 μm)
4. View estimated scan time
5. Click "Run Auto-Focus"
6. See optimal Z position and focus curve

**API Endpoint:** `POST /api/autofocus`

---

### 3. RAG Optimization Agent ✨

**What it does:**
- AI-powered parameter recommendations
- Literature-based reasoning
- Sample-specific optimization

**How to use:**
1. Select sample type (cell, SERS substrate, tissue, polymer, graphene)
2. Select purpose (qualitative, quantitative, mapping)
3. Click "Get Recommendations"
4. View recommended parameters:
   - Laser power
   - Exposure time
   - Accumulations
   - Grating
5. Read AI reasoning and expected peaks

**API Endpoint:** `POST /api/optimize-parameters`

---

### 4. Hardware Control Agent 💻

**What it does:**
- Natural language hardware control
- Stage movement, laser control, acquisition
- Command history tracking

**How to use:**
1. Type natural language command or click example
2. Press Enter or click Send
3. View execution result
4. Check command history

**Example commands:**
- `Move stage to X=100, Y=200`
- `Set laser power to 10 mW`
- `Map this 10×10 μm region with 1 μm steps`
- `Acquire spectrum with 2 second exposure`
- `Turn laser on`

**API Endpoint:** `POST /api/hardware-command`

---

### 5. Troubleshooting Agent 🔧

**What it does:**
- Diagnoses issues
- Provides step-by-step solutions
- Shows probability-ranked causes
- Runs automated system checks

**How to use:**
1. Describe your issue or select common issue
2. Click "Diagnose Issue"
3. View diagnostic report with:
   - Issue summary
   - Top 3 possible causes (ranked by probability)
   - Diagnostic checklist for each cause
   - Specific fixes
   - Automated system check results
   - Current system status

**Common issues:**
- Weak Signal
- CCD Noise
- Peak Position Wrong
- Saturation
- No Signal
- Focus Problems

**API Endpoint:** `GET /api/troubleshoot?issue=...`

## 🎨 UI Features

### Beautiful Animations
- Smooth slide-in from right
- Fade-in backdrop
- Smooth transitions

### Responsive Design
- Full-width on mobile
- 2/3 width on tablet
- 1/2 width on desktop

### Accessibility
- Keyboard navigation
- Focus management
- ARIA labels
- Screen reader friendly

## 🔗 API Integration

All panels connect to the backend API at `http://localhost:8000`

### Testing Backend Connectivity

```bash
# Check API status
curl http://localhost:8000

# Test specific endpoints
curl -X POST http://localhost:8000/api/autofocus \
  -H "Content-Type: application/json" \
  -d '{"initial_z": 0, "z_range": 100, "z_step": 5}'
```

## 🎯 Quick Demo Flow

Try this complete workflow:

1. **Optimize Parameters** first
   - Select "cell" sample type
   - Get AI recommendations

2. **Analyze Image**
   - Choose SERS hotspots mode
   - Capture & analyze
   - See detected positions

3. **Auto-Focus**
   - Use hybrid mode
   - Set 100 μm range, 5 μm steps
   - Find optimal focus

4. **Hardware Control**
   - Command: "Move to first ROI position"
   - Command: "Acquire spectrum with 2s exposure"

5. **Troubleshoot** (if needed)
   - Describe any issues
   - Get diagnostic help

## 🐛 Troubleshooting the UI

### Panel won't open?
- Check browser console (F12)
- Verify frontend is running (`http://localhost:3000`)
- Refresh page (Ctrl+R)

### API errors?
- Verify backend is running (`http://localhost:8000`)
- Check backend logs
- Ensure CORS is configured

### Styling issues?
- Clear browser cache
- Check Tailwind classes are loading
- Verify CSS animations in `index.css`

## 🚀 Next Steps

- Add real-time spectrum visualization
- Add progress indicators for long operations
- Add data export functionality
- Add session persistence
- Add collaborative features

---

**Enjoy your fully interactive Raman-GPT system! 🔬✨**

