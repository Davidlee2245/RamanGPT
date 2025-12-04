# Raman Spectrum Acquisition - Call Hierarchy

## Single Spectrum Acquisition Call Chain

```
User Interface
    │
    └─> btn_acquireSingle_Click() [MainForm.cs:4733]
            │
            ├─> Setup UI and flags
            │   ├─> Stop optical camera if running
            │   ├─> Configure beam splitter (MotorControl)
            │   └─> Initialize data structures
            │
            └─> Start Acquisition Thread
                    │
                    └─> m_threadAcquireSingle = new Thread(AcquireSingle)
                            │
                            └─> AcquireSingle() [MainForm.cs:4226]
                                    │
                                    ├─> AndorCCDControl.AcquireSingle(ref iDataBuffer) [AndorCCDControl.cs:528]
                                    │       │
                                    │       ├─> Setup data buffer
                                    │       │   └─> iDataBuffer = new int[m_iDataLength]
                                    │       │
                                    │       ├─> Start Hardware Acquisition
                                    │       │   └─> m_andor.StartAcquisition() [AndorSDK:564]
                                    │       │           └─> ATMCD64CS.dll (Andor Driver)
                                    │       │
                                    │       ├─> Wait for Completion
                                    │       │   └─> while (iStatus == 20072) {
                                    │       │           └─> m_andor.WaitForAcquisition() [AndorSDK:580]
                                    │       │           └─> m_andor.GetMostRecentImage() (for progress)
                                    │       │       }
                                    │       │
                                    │       ├─> Retrieve Data
                                    │       │   └─> m_andor.GetAcquiredData(iDataBuffer) [AndorSDK:618]
                                    │       │           └─> ATMCD64CS.dll
                                    │       │
                                    │       └─> Process Raw Data
                                    │           ├─> Array.Reverse() (if needed)
                                    │           ├─> Average accumulations (if applicable)
                                    │           └─> Fix dead pixels (if applicable)
                                    │
                                    ├─> Store Data
                                    │   └─> m_spectrumData.SetYAxisData(iDataBuffer) [SpectrumData.cs]
                                    │
                                    ├─> Update ROI
                                    │   └─> m_spectrumData.UpdateROI() [SpectrumData.cs]
                                    │
                                    ├─> Apply Analysis (if enabled)
                                    │   ├─> m_spectrumData.BackgroundSubtraction() [SpectrumData.cs:56]
                                    │   │   └─> Analysis.BackSubByPolyFit/MDE/Manual/Data()
                                    │   │
                                    │   └─> m_spectrumData.Smoothing() [SpectrumData.cs:143]
                                    │       └─> Analysis.SmoothBySavitzkiGoray/MovingAverage/Median()
                                    │
                                    └─> Update Display
                                        ├─> UpdateChart() [MainForm.cs]
                                        ├─> UpdateSpectrumImageChart() [MainForm.cs]
                                        ├─> Update3DChart() [MainForm.cs]
                                        └─> UpdateROI() [MainForm.cs]
```

---

## Real-Time Acquisition Call Chain

```
User Interface
    │
    └─> btn_acquireRealTime_Click() [MainForm.cs:5048]
            │
            ├─> Setup (similar to single acquisition)
            │
            └─> Start Acquisition Thread
                    │
                    └─> m_threadAcquireRealTime = new Thread(AcquireRealTime)
                            │
                            └─> AcquireRealTime() [MainForm.cs:4480]
                                    │
                                    └─> while (m_bIsAcquiringRealTime) {
                                            │
                                            └─> [Same as AcquireSingle but in loop]
                                        }
```

---

## 2D Mapping Acquisition Call Chain

```
User Interface
    │
    └─> btn_startMapping_Click() [MainForm.cs]
            │
            ├─> Configure mapping parameters
            │   ├─> Map size (X, Y)
            │   ├─> Step size
            │   └─> Origin position
            │
            └─> Start Mapping Thread
                    │
                    └─> m_threadMapping = new Thread(ProcessMapping2Axis)
                            │
                            └─> ProcessMapping2Axis() [MainForm.cs:10094]
                                    │
                                    └─> for (y = 0; y < mapSizeY; y++) {
                                            for (x = 0; x < mapSizeX; x++) {
                                                │
                                                ├─> Move Stage
                                                │   └─> m_stageControl.MoveAbsolute(x, y, z)
                                                │       └─> Stage hardware communication
                                                │
                                                ├─> Wait for settling
                                                │   └─> Thread.Sleep(settlementTime)
                                                │
                                                ├─> Acquire Spectrum
                                                │   └─> AndorCCDControl.AcquireSingle(ref iDataBuffer)
                                                │       └─> [Same as single acquisition]
                                                │
                                                ├─> Store in Map
                                                │   └─> m_mappingData.m_listMapSpectrum.Add(spectrum)
                                                │
                                                └─> Update Display
                                                    └─> DisplayMapping2Axis()
                                            }
                                        }
```

---

## Spectrum Scanning Call Chain

```
User Interface
    │
    └─> btn_startScanning_Click() [MainForm.cs:17983]
            │
            ├─> Validate parameters
            │   ├─> Start wavelength
            │   ├─> End wavelength
            │   └─> Step size (for HRS)
            │
            └─> Start Scanning Thread
                    │
                    └─> m_threadScanning = new Thread(SpectrumScanning)
                            │
                            └─> SpectrumScanning() [MainForm.cs:17385]
                                    │
                                    ├─> Calculate scan positions
                                    │   └─> wavelengthPositions = CalculateScanRange()
                                    │
                                    └─> for each wavelength position {
                                            │
                                            ├─> Move Grating
                                            │   └─> m_motorControl.MoveGrating(wavelength)
                                            │       └─> EziMOTIONPlusE.dll
                                            │
                                            ├─> Wait for settling
                                            │
                                            ├─> Acquire Spectrum
                                            │   └─> AndorCCDControl.AcquireSingle(ref iDataBuffer)
                                            │
                                            ├─> Store partial spectrum
                                            │   └─> scanData.Add(wavelength, iDataBuffer)
                                            │
                                            └─> Update display
                                        }
                                        │
                                        └─> Reconstruct full spectrum
                                            └─> Combine all partial spectra into complete spectrum
```

---

## Data Flow Diagram

```
┌─────────────────────────────────────────────────────────────┐
│                         User Interface                       │
│                         (MainForm.cs)                        │
└───────────────────────┬─────────────────────────────────────┘
                        │
                        ├─ Configuration ─> SysParam
                        │                    └─ Acquisition settings
                        │                    └─ Camera parameters
                        │
                        └─ Acquisition Request
                                │
        ┌───────────────────────┴───────────────────────┐
        │                                                │
        ▼                                                ▼
┌──────────────────┐                          ┌──────────────────┐
│  Acquisition     │                          │   Motor/Stage    │
│  Thread          │                          │   Control        │
│  (MainForm.cs)   │                          │                  │
└────────┬─────────┘                          └──────────────────┘
         │                                               │
         │ Request                                       │ Move
         ▼                                               ▼
┌──────────────────┐                          ┌──────────────────┐
│  CCD Control     │                          │   Hardware       │
│  (AndorCCD       │◄────────────────────────►│   Motors/Stage   │
│   Control.cs)    │    Check ready state     │                  │
└────────┬─────────┘                          └──────────────────┘
         │
         │ SDK Call
         ▼
┌──────────────────┐
│   Andor SDK      │
│  (ATMCD64CS.dll) │
└────────┬─────────┘
         │
         │ Hardware I/O
         ▼
┌──────────────────┐
│   CCD Camera     │
│   (Hardware)     │
└────────┬─────────┘
         │
         │ Raw Data
         ▼
┌──────────────────┐
│  Data Processing │
│  (SpectrumData   │
│   .cs)           │
└────────┬─────────┘
         │
         ├─ Background Subtraction
         ├─ Smoothing
         ├─ Peak Finding
         └─ ROI Analysis
                │
                ▼
┌──────────────────┐
│   Data Storage   │
│  (SpectrumData,  │
│   MappingData)   │
└────────┬─────────┘
         │
         ▼
┌──────────────────┐
│  Display Update  │
│  (Charts, UI)    │
└──────────────────┘
```

---

## Thread Management

```
Main UI Thread (MainForm)
    │
    ├─> Acquisition Threads
    │   ├─> m_threadAcquireSingle
    │   ├─> m_threadAcquireRealTime
    │   └─> m_threadScanning
    │
    ├─> Mapping Threads
    │   ├─> m_threadMapping (2D/3D)
    │   └─> m_threadPointMapping
    │
    └─> Display Update Thread
        └─> Invoke() calls back to UI thread for chart updates
```

**Thread Synchronization:**
- Flags: `m_bIsAcquiringSingle`, `m_bIsAcquiringRealTime`, `m_bIsScanning`, `m_bIsProcessMapping`
- Mutex checks prevent multiple simultaneous acquisitions
- `Invoke()` used for UI updates from worker threads

---

## Detailed Function Dependencies

### AndorCCDControl.AcquireSingle()
**Depends on:**
- `SetupAcquisition()` - Must be called first to configure camera
- `m_sysParam.m_andorIdus.*` - System parameters
- `m_andor.*` - Andor SDK wrapper

**Calls:**
- `m_andor.StartAcquisition()`
- `m_andor.GetStatus()`
- `m_andor.WaitForAcquisition()`
- `m_andor.GetMostRecentImage()`
- `m_andor.GetAcquiredData()`

**Called by:**
- `MainForm.AcquireSingle()` - Single acquisition
- `MainForm.AcquireRealTime()` - Real-time acquisition
- `MainForm.ProcessMapping2Axis()` - Mapping
- `MainForm.SpectrumScanning()` - Scanning

### SpectrumData.BackgroundSubtraction()
**Depends on:**
- `m_dYAxisData` - Raw spectrum data
- `m_dXAxisData` - Wavelength calibration
- `AnalysisParam` - Analysis settings

**Calls:**
- `Analysis.BackSubByPolyFit()`
- `Analysis.BackSubByMDE()`
- `Analysis.BackSubByManual()`
- `Analysis.BackSubByData()`

**Called by:**
- `MainForm.AcquireSingle()` - After data acquisition
- `MainForm.btn_backSub_Click()` - Manual background subtraction

### MainForm.UpdateChart()
**Depends on:**
- `m_spectrumData` - Spectrum data to display
- `chart_spectrum` - LightningChart control

**Calls:**
- Chart series update methods
- `chart_spectrum.ViewXY.LineSeries[].Points`

**Called by:**
- `AcquireSingle()` - After acquisition
- `AcquireRealTime()` - Continuous updates
- Various UI event handlers

---

## Hardware Communication Flow

```
Application Layer (C#)
    │
    ├─> AndorCCDControl.cs
    │   └─> AndorSDK wrapper class
    │       └─> ATMCD64CS.dll (C# wrapper)
    │           └─> atmcd64d.dll (Native Andor driver)
    │               └─> USB/PCIe Communication
    │                   └─> CCD Camera Hardware
    │
    ├─> MotorControl.cs
    │   └─> EziMOTIONPlusE.dll
    │       └─> Serial/USB Communication
    │           └─> Motor Controller
    │
    └─> StageControl.cs
        └─> Stage driver DLL
            └─> Serial/USB Communication
                └─> XYZ Stage
```

---

## Error Handling Flow

```
Hardware Error
    │
    ├─> Andor SDK returns error code (!= 20002)
    │   └─> AndorCCDControl catches error
    │       └─> Sets m_strErrorMsg
    │       └─> Calls m_mainForm.UpdateLog()
    │       └─> Returns false
    │           └─> MainForm.AcquireSingle() checks return value
    │               └─> Shows MessageBox to user
    │
    └─> Exception in thread
        └─> try-catch in AcquireSingle()
            └─> UpdateLog(ex.Message)
            └─> MessageBox.Show(ex.Message)
            └─> Set m_bIsAcqDone = true
```

---

## State Machine for Acquisition

```
                    ┌──────────┐
                    │   IDLE   │
                    └────┬─────┘
                         │
                         │ User clicks acquire
                         ▼
                    ┌──────────┐
                    │  SETUP   │
                    │          │
                    │ - Stop   │
                    │   camera │
                    │ - Config │
                    └────┬─────┘
                         │
                         │ Start thread
                         ▼
                    ┌──────────┐
           ┌───────>│ACQUIRING │<───────┐
           │        │          │        │
           │        │ - Start  │        │
           │        │ - Wait   │        │
           │        │ - Get    │        │
           │        │   data   │        │
           │        └────┬─────┘        │
           │             │              │
           │ Loop        │ Complete     │ Real-time
           │             ▼              │ mode
           │        ┌──────────┐        │
           │        │PROCESSING│        │
           │        │          │        │
           │        │ - Store  │        │
           │        │ - Analyze│        │
           │        │ - Display│        │
           │        └────┬─────┘        │
           │             │              │
           └─────────────┴──────────────┘
                         │
                         │ Done or abort
                         ▼
                    ┌──────────┐
                    │CLEANUP & │
                    │  IDLE    │
                    └──────────┘
```

---

## Key Interfaces

### ICloneable (SpectrumData)
```csharp
public class SpectrumData : ICloneable
{
    public object Clone() { ... }
}
```
Allows deep copying of spectrum data for mapping operations.

### SDK Interface (AndorSDK)
```csharp
public class AndorSDK
{
    public uint Initialize(string dir);
    public uint StartAcquisition();
    public uint GetStatus(ref int status);
    public uint GetAcquiredData(int[] arr, uint size);
    // ... more methods
}
```

---

## Common Call Patterns

### Pattern 1: Single Acquisition
```
UI Event → Thread Start → CCD Control → SDK → Hardware → Data Return → Processing → Display
```

### Pattern 2: Mapping Acquisition  
```
UI Event → Thread Start → Loop {
    Stage Move → Settle → CCD Acquire → Store
} → Display Map
```

### Pattern 3: Scanning Acquisition
```
UI Event → Thread Start → Loop {
    Motor Move → Settle → CCD Acquire → Store
} → Reconstruct → Display
```


