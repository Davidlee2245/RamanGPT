# Raman Spectrum Acquisition - File and Function Overview

This document provides a comprehensive overview of files and functions related to Raman spectrum acquisition in the RAON-Spec software.

## Key Files Overview

### 1. **MainForm.cs** (Main Application Controller)
**Location:** `/software/decompile/RAON-Spec/MainForm.cs`

The main form that orchestrates all spectrum acquisition operations.

#### Key Acquisition Button Handlers:
- **`btn_acquireSingle_Click()`** (Line 4733)
  - Triggers single spectrum acquisition
  - Handles initialization and setup for single acquisition mode
  - Starts the `AcquireSingle()` thread
  
- **`btn_acquireRealTime_Click()`** (Line 5048)
  - Triggers real-time continuous spectrum acquisition
  - Similar setup to single acquisition but for continuous mode
  - Starts the `AcquireRealTime()` thread

- **`btn_startScanning_Click()`** (Line 17983)
  - Handles various scanning modes:
    - Spectrum Scanning
    - HRS (High Resolution Scanning)
    - Z-Axis Scanning
    - Multi-point Scanning

#### Core Acquisition Thread Functions:
- **`AcquireSingle()`** (Line 4226)
  - Thread function for single acquisition
  - Calls CCD control's `AcquireSingle()` method
  - Processes data: sets Y-axis data, updates ROI, applies analysis
  - Updates charts and displays

- **`AcquireRealTime()`** (Line 4480)
  - Thread function for real-time continuous acquisition
  - Similar to `AcquireSingle()` but runs in a loop

- **`SpectrumScanning()`** (Line 17385)
  - Performs wavelength scanning by moving grating
  - Acquires spectrum at multiple wavelength positions

- **`ZScanning()`** (Line 17651)
  - Performs Z-axis depth scanning
  - Moves stage in Z direction and acquires at each position

- **`MultiPointsScanning()`** (Line 17736)
  - Performs multi-point spatial mapping
  - User selects points on optical image, system acquires at each point

#### Mapping Functions:
- **`ProcessMapping2Axis()`** (Line 10094)
  - 2D spatial mapping (X-Y plane)
  - Moves stage in grid pattern, acquires spectrum at each position

- **`ProcessMapping3Axis()`** (Line 10577)
  - 3D spatial mapping (X-Y-Z volume)
  - Extended 2D mapping with multiple Z layers

- **`ProcessPointMapping2Axis()`** (Line 10364)
  - 2D point-by-point mapping

- **`ProcessPointMapping3Axis()`** (Line 10876)
  - 3D point-by-point mapping

---

### 2. **AndorCCDControl.cs** (Andor iDus CCD Interface)
**Location:** `/software/decompile/RAON-Spec/AndorCCDControl.cs`

Controls Andor iDus CCD camera for spectrum detection.

#### Key Functions:
- **`Initialize()`** (Line 39)
  - Initializes Andor SDK
  - Gets detector capabilities and parameters
  - Configures readout speeds

- **`AcquireSingle(ref int[] iDataBuffer)`** (Line 528)
  - Main acquisition method
  - Calls `m_andor.StartAcquisition()` (Line 564)
  - Waits for acquisition with `m_andor.WaitForAcquisition()` (Line 580)
  - Retrieves data with `m_andor.GetAcquiredData()` (Line 618)
  - Handles data processing (reversal, averaging, dead pixel correction)

- **`GetAcquiredData(ref int[] iDataBuffer)`** (Line 753)
  - Retrieves acquired data from CCD
  - Called by acquisition thread

- **`SetupAcquisition()`**
  - Configures acquisition parameters
  - Sets readout mode, acquisition mode, exposure time, etc.

- **`AbortAcquisition()`**
  - Stops ongoing acquisition

#### Acquisition Modes Supported:
- **SINGLE**: Single exposure
- **ACCUMULATE**: Multiple exposures accumulated
- **KINETIC**: Time-series acquisition
- **RUN_TIL_ABORT**: Continuous acquisition

#### Readout Modes:
- **FVB** (Full Vertical Binning): Single spectrum
- **SINGLE_TRACK**: Single horizontal track
- **MULTI_TRACK**: Multiple horizontal tracks
- **IMAGE**: Full 2D image

---

### 3. **AndorEMCCDControl.cs** (Andor EMCCD Interface)
**Location:** `/software/decompile/RAON-Spec/AndorEMCCDControl.cs`

Controls Andor EMCCD camera (similar to iDus but with EM gain capability).

#### Key Functions:
- **`Initialize()`** (Line 39)
  - Similar to AndorCCDControl
  - Additional EM gain configuration

- **`AcquireSingle(ref int[] iDataBuffer)`** (Line 561)
  - Similar structure to AndorCCDControl
  - Calls `m_andor.StartAcquisition()` (Line 597)
  - Calls `m_andor.GetAcquiredData()` (Line 665)
  - Handles EM gain-specific data reversal

- Same acquisition and readout modes as AndorCCDControl

---

### 4. **SpectrumData.cs** (Data Structure and Analysis)
**Location:** `/software/decompile/RAON-Spec/SpectrumData.cs`

Handles spectrum data storage, processing, and analysis.

#### Key Components:

##### Data Members:
- `m_dXAxisData`: X-axis data (wavelength/wavenumber)
- `m_dYAxisData`: Y-axis data (intensity)
- `m_iXPixels`: Number of X pixels
- `m_iYPixels`: Number of Y pixels
- `m_sysParam`: System parameters
- `m_listRois`: List of Regions of Interest

##### Key Methods:
- **`SetXAxisData()`**: Sets X-axis calibration data
- **`SetYAxisData()`**: Sets acquired intensity data
- **`BackgroundSubtraction()`** (Line 56)
  - Performs background subtraction
  - Methods: POLYFIT, MDE, MANUAL, FILE, CURRENT

- **`Smoothing()`** (Line 143)
  - Smooths spectrum data
  - Methods: Savitzky-Golay, Moving Average, Median

- **`GetBackgroundData()`** (Line 185)
  - Loads background spectrum from file

##### Analysis Class:
Contains static methods for spectrum analysis:
- Background subtraction algorithms
- Peak finding
- Smoothing filters
- ROI calculations

---

### 5. **MappingData.cs** (Mapping Data Structure)
**Location:** `/software/decompile/RAON-Spec/MappingData.cs`

Stores and manages spatial mapping data.

#### Key Components:
- `m_spectrumData`: Single spectrum data reference
- `m_listMapSpectrum`: List of spectra from all map positions
- `m_iMapSizeX`, `m_iMapSizeY`, `m_iMapSizeZ`: Map dimensions
- `m_acqTime`: Acquisition timestamp

#### Key Methods:
- **`LoadMap()`**: Loads mapping data from file
- **`SaveMap()`**: Saves mapping data to binary file
- **`SaveMapCsv()`**: Exports mapping data to CSV format
- ROI analysis methods for map data

---

### 6. **Other CCD Control Files**

#### **MightexCCDControl.cs**
Controls Mightex USB camera

#### **PointGreyCCDControl.cs**
Controls Point Grey (FLIR) camera

#### **ToupTekCCDControl.cs**
Controls ToupTek camera

These are primarily for optical imaging, not spectrum acquisition.

---

## Spectrum Acquisition Flow

### Single Acquisition Flow:
```
1. User clicks "Acquire Single" button
   ↓
2. btn_acquireSingle_Click() executes
   ↓
3. Setup:
   - Stop optical camera if running
   - Configure beam splitter
   - Set acquisition parameters
   - Initialize data buffers
   ↓
4. Start acquisition thread: m_threadAcquireSingle
   ↓
5. AcquireSingle() thread executes:
   a. Call AndorCCDControl.AcquireSingle(ref iDataBuffer)
      ↓
   b. Inside AndorCCDControl.AcquireSingle():
      - Call m_andor.StartAcquisition()
      - Wait with m_andor.WaitForAcquisition()
      - Retrieve with m_andor.GetAcquiredData()
      - Process data (reverse, average, dead pixel fix)
      ↓
   c. Back in MainForm.AcquireSingle():
      - Store in m_spectrumData.SetYAxisData()
      - Update ROIs
      - Apply background subtraction if enabled
      - Apply smoothing if enabled
      ↓
6. Update displays:
   - UpdateChart()
   - UpdateSpectrumImageChart()
   - Update3DChart()
   - UpdateROI()
```

### Real-Time Acquisition Flow:
Similar to single acquisition but runs in continuous loop until stopped.

### Mapping Acquisition Flow:
```
1. User configures mapping parameters (area, step size)
   ↓
2. User clicks start mapping
   ↓
3. ProcessMapping2Axis() or ProcessMapping3Axis() executes
   ↓
4. For each position in grid:
   a. Move stage to position
   b. Wait for settling
   c. Acquire spectrum (calls AcquireSingle internally)
   d. Store in m_mappingData.m_listMapSpectrum
   e. Update display
   ↓
5. After completion, display map results
```

### Scanning Acquisition Flow:
```
1. User selects scanning type and parameters
   ↓
2. SpectrumScanning(), ZScanning(), or MultiPointsScanning() executes
   ↓
3. For each scan position:
   a. Move hardware (grating or stage)
   b. Acquire spectrum
   c. Store in data structure
   d. Update display
   ↓
4. Reconstruct full spectrum or 3D dataset
```

---

## Hardware Control Integration

### CCD Camera:
- **Andor SDK** (`ATMCD64CS.dll`): Core driver for Andor cameras
- Supports multiple acquisition modes and readout modes
- Real-time status monitoring during acquisition

### Stage Control:
- Used for spatial mapping and Z-scanning
- Controlled via `StageControl.cs`
- Supports XYZ positioning

### Motor Control:
- Controls optical components (filters, beam splitter, pinhole)
- Controlled via `MotorControl.cs`
- Uses `EziMOTIONPlusE.dll` for motor driver

### Spectrometer:
- Grating control for wavelength selection
- Used in spectrum scanning mode

---

## Data Output Formats

### Binary Format (.dat):
- Custom binary format
- Stores full acquisition parameters and metadata
- Includes system configuration
- Fast read/write

### CSV Format:
- Human-readable text format
- Exports X-axis (wavelength) and Y-axis (intensity) data
- Can export individual spectra or mapping data
- Compatible with external analysis software

### Image Format:
- Saves displayed charts as images
- Supports various image formats

---

## Key Data Types

### Acquisition Modes:
- `SINGLE`: Single exposure
- `ACCUMULATE`: Multiple accumulated exposures
- `KINETIC`: Time-series
- `RUN_TIL_ABORT`: Continuous

### Data Types:
- `SINGLE`: Single spectrum
- `KINETIC_SINGLE`: Time-series single spectrum
- `MULTI_TRACK`: Multiple track readout
- `KINETIC_MULTI_TRACK`: Time-series multi-track
- `IMAGE`: 2D image
- `KINETIC_IMAGE`: Time-series 2D images
- `SPECTRUM_SCANNING`: Wavelength scanning
- `HRS_SCANNING`: High-resolution scanning
- `Z_SCANNING`: Depth scanning
- `MULTI_POINTS_SCANNING`: Multi-point mapping

---

## Summary of Key Functions for Spectrum Acquisition

| Function | File | Purpose |
|----------|------|---------|
| `btn_acquireSingle_Click()` | MainForm.cs | Start single acquisition |
| `btn_acquireRealTime_Click()` | MainForm.cs | Start real-time acquisition |
| `btn_startScanning_Click()` | MainForm.cs | Start scanning |
| `AcquireSingle()` | MainForm.cs | Single acquisition thread |
| `AcquireRealTime()` | MainForm.cs | Real-time acquisition thread |
| `SpectrumScanning()` | MainForm.cs | Spectrum scanning thread |
| `ProcessMapping2Axis()` | MainForm.cs | 2D mapping acquisition |
| `ProcessMapping3Axis()` | MainForm.cs | 3D mapping acquisition |
| `AndorCCDControl.AcquireSingle()` | AndorCCDControl.cs | Hardware acquisition |
| `AndorCCDControl.StartAcquisition()` | AndorCCDControl.cs | Start CCD acquisition |
| `AndorCCDControl.GetAcquiredData()` | AndorCCDControl.cs | Retrieve CCD data |
| `SpectrumData.SetYAxisData()` | SpectrumData.cs | Store spectrum data |
| `SpectrumData.BackgroundSubtraction()` | SpectrumData.cs | Process spectrum |
| `SpectrumData.Smoothing()` | SpectrumData.cs | Smooth spectrum |

---

## Notes for Development

### To Add New Acquisition Features:
1. Add UI controls in `MainForm.Designer.cs`
2. Create button click handler in `MainForm.cs`
3. Create acquisition thread function
4. Call appropriate CCD control methods
5. Process and store data in `SpectrumData`
6. Update display functions

### To Support New CCD Cameras:
1. Create new CCD control class (e.g., `NewCCDControl.cs`)
2. Implement `Initialize()`, `AcquireSingle()`, `SetupAcquisition()` methods
3. Add CCD type to `SysParam.CCD_TYPE` enum
4. Update `MainForm` to handle new CCD type
5. Add vendor SDK DLL to project

### To Modify Data Processing:
1. Edit methods in `SpectrumData.cs`
2. Add new analysis methods in `SpectrumData.Analysis` class
3. Update display functions to show new processed data

---

## Related Files

- **Constants.cs**: Defines enumerations and constants
- **SysParam.cs**: System parameters and configuration
- **IniFile.cs**: Configuration file I/O
- **ImageChartControl.cs**: Chart display control
- **StageControl.cs**: Stage positioning
- **MotorControl.cs**: Motor control for optical components

---

**Last Updated:** November 18, 2025
**Document Version:** 1.0

