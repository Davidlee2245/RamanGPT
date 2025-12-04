# Quick Reference: Raman Spectrum Acquisition Functions

## Main Acquisition Entry Points (MainForm.cs)

### 1. Single Spectrum Acquisition
```csharp
// Line 4733
private void btn_acquireSingle_Click(object sender, EventArgs e)
```
**Thread:** `AcquireSingle()` (Line 4226)
**Description:** Acquires a single spectrum or kinetic series

### 2. Real-Time Acquisition
```csharp
// Line 5048  
private void btn_acquireRealTime_Click(object sender, EventArgs e)
```
**Thread:** `AcquireRealTime()` (Line 4480)
**Description:** Continuous real-time spectrum display

### 3. Scanning Acquisition
```csharp
// Line 17983
private void btn_startScanning_Click(object sender, EventArgs e)
```
**Threads:** 
- `SpectrumScanning()` (Line 17385) - Wavelength scanning
- `ZScanning()` (Line 17651) - Depth scanning  
- `MultiPointsScanning()` (Line 17736) - Multi-point spatial

---

## CCD Hardware Control (AndorCCDControl.cs)

### Core Acquisition Function
```csharp
// Line 528
public bool AcquireSingle(ref int[] iDataBuffer)
{
    // Setup data buffer
    iDataBuffer = new int[m_sysParam.m_andorIdus.m_iDataLength];
    
    // Start acquisition
    uint nErrorCode = m_andor.StartAcquisition();  // Line 564
    
    // Wait for completion
    while (iStatus == 20072) {
        m_andor.WaitForAcquisition();  // Line 580
        // Update progress...
    }
    
    // Get data
    m_andor.GetAcquiredData(iDataBuffer, ...);  // Line 618
    
    // Process data (reverse, average, dead pixel correction)
    
    return true;
}
```

### Other Key Functions
```csharp
// Line 753
public bool GetAcquiredData(ref int[] iDataBuffer)

// Abort ongoing acquisition
public void AbortAcquisition()

// Configure acquisition parameters
public void SetupAcquisition()
```

---

## CCD Hardware Control (AndorEMCCDControl.cs)

### Core Acquisition Function  
```csharp
// Line 561
public bool AcquireSingle(ref int[] iDataBuffer)
```
Similar structure to AndorCCDControl but with EM gain handling.

---

## Data Processing (SpectrumData.cs)

### Data Storage
```csharp
// Set acquired intensity data
public void SetYAxisData(int[] yData)

// Set wavelength calibration
public void SetXAxisData(double[] xData)
```

### Analysis Methods
```csharp
// Line 56
public bool BackgroundSubtraction(AnalysisParam analysisParam)
// Methods: POLYFIT, MDE, MANUAL, FILE, CURRENT

// Line 143  
public void Smoothing(AnalysisParam analysisParam)
// Methods: Savitzky-Golay, Moving Average, Median

// Line 185
public bool GetBackgroundData(string strFilePath)
// Load background from file
```

---

## Mapping Acquisition (MainForm.cs)

### 2D Mapping
```csharp
// Line 10094
private void ProcessMapping2Axis()
```
Spatial X-Y grid mapping

### 3D Mapping
```csharp
// Line 10577
private void ProcessMapping3Axis()
```
Spatial X-Y-Z volume mapping

---

## Typical Acquisition Sequence

### Basic Single Acquisition:
```csharp
// 1. User clicks button
btn_acquireSingle_Click()
    ↓
// 2. Setup and start thread
m_threadAcquireSingle = new Thread(new ThreadStart(AcquireSingle));
m_threadAcquireSingle.Start();
    ↓
// 3. Acquisition thread
AcquireSingle()
    ↓
// 4. Call CCD control
m_andorIdusControl.AcquireSingle(ref iDataBuffer)
    ↓
// 5. Store and process
m_spectrumData.SetYAxisData(iDataBuffer);
m_spectrumData.BackgroundSubtraction(...)
    ↓
// 6. Update display
UpdateChart()
```

### Mapping Acquisition:
```csharp
// 1. Configure mapping parameters
// 2. Start mapping
btn_startMapping_Click()
    ↓
// 3. For each position
for (x, y, z in grid) {
    // Move stage
    m_stageControl.MoveAbsolute(x, y, z)
    
    // Acquire spectrum
    m_andorIdusControl.AcquireSingle(ref iDataBuffer)
    
    // Store in map
    m_mappingData.m_listMapSpectrum.Add(iDataBuffer)
}
```

---

## Key Parameters

### Acquisition Modes (SysParam.AndorIdus.ACQUISITION_MODE):
- `SINGLE` - Single exposure
- `ACCUMULATE` - Multiple exposures accumulated  
- `KINETIC` - Time series acquisition
- `RUN_TIL_ABORT` - Continuous

### Readout Modes (SysParam.AndorIdus.READOUT_MODE):
- `FVB` - Full Vertical Binning (1D spectrum)
- `SINGLE_TRACK` - Single horizontal track
- `MULTI_TRACK` - Multiple tracks
- `IMAGE` - Full 2D image

### Data Types (Constants.DATA_TYPE):
- `SINGLE` - Single spectrum
- `KINETIC_SINGLE` - Time series single
- `MULTI_TRACK` - Multi-track spectrum
- `IMAGE` - 2D image
- `SPECTRUM_SCANNING` - Wavelength scan
- `Z_SCANNING` - Depth scan
- `MULTI_POINTS_SCANNING` - Multi-point map

---

## Critical Hardware Interface

### Andor SDK Calls (via AndorSDK class):
```csharp
// Initialize camera
uint Initialize(string currentDirectory)

// Start data acquisition  
uint StartAcquisition()

// Wait for acquisition to complete
uint WaitForAcquisition()

// Get acquired data
uint GetAcquiredData(int[] arr, uint size)

// Get camera status
uint GetStatus(ref int status)

// Abort acquisition
uint AbortAcquisition()
```

### Status Codes:
- `20002` - DRV_SUCCESS
- `20072` - DRV_ACQUIRING (in progress)
- `20073` - DRV_IDLE

---

## File Locations Summary

| Component | File Path |
|-----------|-----------|
| Main UI & Control | `/software/decompile/RAON-Spec/MainForm.cs` |
| Andor iDus CCD | `/software/decompile/RAON-Spec/AndorCCDControl.cs` |
| Andor EMCCD | `/software/decompile/RAON-Spec/AndorEMCCDControl.cs` |
| Spectrum Data | `/software/decompile/RAON-Spec/SpectrumData.cs` |
| Mapping Data | `/software/decompile/RAON-Spec/MappingData.cs` |
| Constants | `/software/decompile/RAON-Spec/Constants.cs` |
| System Params | `/software/decompile/RAON-Spec/SysParam.cs` |

---

## Common Modifications

### To change exposure time:
Modify `m_sysParam.m_andorIdus.m_fExposureTime` before calling `SetupAcquisition()`

### To change accumulation count:
Modify `m_sysParam.m_andorIdus.m_iNumOfAccum`

### To enable/disable background subtraction:
Set `m_spectrumData.m_analysisParam.m_bEnableBackSub`

### To add new analysis method:
Add method to `SpectrumData.Analysis` class

---

## Debugging Tips

### Check acquisition status:
Monitor `m_bIsAcquiringSingle`, `m_bIsAcquiringRealTime`, `m_bIsScanning` flags

### View error messages:
Check `m_strErrorMsg` in CCD control classes

### Trace data flow:
1. Button click → Thread start
2. Thread → CCD control  
3. CCD control → Andor SDK
4. Data return → SpectrumData
5. Processing → Display update

---

**Quick Start for New Developers:**

1. **To understand acquisition flow:** Start at `btn_acquireSingle_Click()` (MainForm.cs:4733)
2. **To modify hardware control:** Edit `AndorCCDControl.cs` or `AndorEMCCDControl.cs`
3. **To add data processing:** Edit `SpectrumData.cs`
4. **To customize scanning:** Edit scanning functions in `MainForm.cs` (lines 17385+)


