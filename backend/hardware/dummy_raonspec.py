"""
Dummy RAONSpec Hardware API
Simulates RAONSpec Raman spectrometer, stage controller, and CCD
"""

import numpy as np
from typing import Tuple, List, Optional, Dict
from dataclasses import dataclass
from enum import Enum


class AcquisitionMode(Enum):
    SINGLE = "single"
    ACCUMULATE = "accumulate"
    MAPPING = "mapping"
    KINETIC = "kinetic"


class GratingType(Enum):
    GR_600 = 600
    GR_1200 = 1200
    GR_1800 = 1800


@dataclass
class StagePosition:
    x: float  # micrometers
    y: float  # micrometers
    z: float  # micrometers


@dataclass
class SpectrometerSettings:
    grating: GratingType
    center_wavelength: float  # nm
    laser_wavelength: float = 532.0  # nm
    laser_power: float = 50.0  # mW
    filter_angle: float = 0.0  # degrees
    nd_filter: float = 1.0  # optical density


@dataclass
class CCDSettings:
    exposure_time: float  # seconds
    num_accumulations: int = 1
    readout_mode: str = "full_vertical_binning"
    temperature: float = -70.0  # Celsius
    em_gain: int = 1


class DummyRAONSpecStage:
    """Simulates motorized XYZ stage controller"""
    
    def __init__(self):
        self.current_position = StagePosition(x=0.0, y=0.0, z=0.0)
        self.is_connected = False
        self.is_moving = False
        self.movement_speed = 100.0  # um/s
        
    def connect(self) -> bool:
        """Connect to stage controller"""
        print("🎯 Connecting to RAONSpec stage controller...")
        self.is_connected = True
        return True
    
    def disconnect(self) -> bool:
        """Disconnect from stage"""
        print("🎯 Disconnecting stage controller...")
        self.is_connected = False
        return True
    
    def move_absolute(self, x: Optional[float] = None, 
                     y: Optional[float] = None, 
                     z: Optional[float] = None) -> bool:
        """Move to absolute position"""
        if not self.is_connected:
            raise RuntimeError("Stage not connected")
        
        new_pos = StagePosition(
            x=x if x is not None else self.current_position.x,
            y=y if y is not None else self.current_position.y,
            z=z if z is not None else self.current_position.z
        )
        
        print(f"🎯 Moving to absolute position: X={new_pos.x:.2f}, Y={new_pos.y:.2f}, Z={new_pos.z:.2f} μm")
        self.current_position = new_pos
        return True
    
    def move_relative(self, dx: float = 0, dy: float = 0, dz: float = 0) -> bool:
        """Move relative to current position"""
        if not self.is_connected:
            raise RuntimeError("Stage not connected")
        
        self.current_position.x += dx
        self.current_position.y += dy
        self.current_position.z += dz
        
        print(f"🎯 Moved by: dX={dx:.2f}, dY={dy:.2f}, dZ={dz:.2f} μm")
        print(f"   Current position: X={self.current_position.x:.2f}, Y={self.current_position.y:.2f}, Z={self.current_position.z:.2f} μm")
        return True
    
    def get_position(self) -> StagePosition:
        """Get current stage position"""
        return self.current_position
    
    def set_speed(self, speed: float):
        """Set movement speed in um/s"""
        self.movement_speed = speed
        print(f"🎯 Stage speed set to {speed} μm/s")


class DummyRAONSpecCCD:
    """Simulates CCD detector"""
    
    def __init__(self):
        self.settings = CCDSettings(exposure_time=1.0)
        self.is_connected = False
        self.temperature = -70.0
        self.target_temperature = -70.0
        
    def connect(self) -> bool:
        """Connect to CCD"""
        print("📊 Connecting to RAONSpec CCD...")
        self.is_connected = True
        return True
    
    def disconnect(self) -> bool:
        """Disconnect from CCD"""
        print("📊 Disconnecting CCD...")
        self.is_connected = False
        return False
    
    def set_temperature(self, temp: float):
        """Set target CCD temperature"""
        self.target_temperature = temp
        self.temperature = temp  # Simulate instant cooling
        print(f"📊 CCD temperature set to {temp}°C")
    
    def get_temperature(self) -> float:
        """Get current CCD temperature"""
        return self.temperature
    
    def configure(self, settings: CCDSettings):
        """Configure CCD settings"""
        self.settings = settings
        print(f"📊 CCD configured: exposure={settings.exposure_time}s, accumulations={settings.num_accumulations}")
    
    def is_temperature_stable(self) -> bool:
        """Check if CCD temperature is stable"""
        return abs(self.temperature - self.target_temperature) < 0.5


class DummyRAONSpecSpectrometer:
    """Simulates Raman spectrometer"""
    
    def __init__(self):
        self.settings = SpectrometerSettings(
            grating=GratingType.GR_1200,
            center_wavelength=520.0
        )
        self.is_connected = False
        self.laser_on = False
        
    def connect(self) -> bool:
        """Connect to spectrometer"""
        print("🔬 Connecting to RAONSpec spectrometer...")
        self.is_connected = True
        return True
    
    def disconnect(self) -> bool:
        """Disconnect from spectrometer"""
        print("🔬 Disconnecting spectrometer...")
        self.is_connected = False
        return True
    
    def set_grating(self, grating: GratingType):
        """Set grating"""
        self.settings.grating = grating
        print(f"🔬 Grating set to {grating.value} gr/mm")
    
    def set_center_wavelength(self, wavelength: float):
        """Set center wavelength"""
        self.settings.center_wavelength = wavelength
        print(f"🔬 Center wavelength set to {wavelength} nm")
    
    def set_laser_power(self, power: float):
        """Set laser power (0-100 mW)"""
        self.settings.laser_power = max(0, min(100, power))
        print(f"🔬 Laser power set to {self.settings.laser_power:.1f} mW")
    
    def laser_enable(self, enable: bool):
        """Enable/disable laser"""
        self.laser_on = enable
        status = "ON" if enable else "OFF"
        print(f"🔬 Laser {status}")
    
    def configure(self, settings: SpectrometerSettings):
        """Configure spectrometer"""
        self.settings = settings
        print(f"🔬 Spectrometer configured: grating={settings.grating.value}, laser={settings.laser_power}mW")
    
    def acquire_spectrum(self, ccd_settings: CCDSettings) -> np.ndarray:
        """
        Acquire Raman spectrum
        Returns: (wavenumbers, intensities) tuple
        """
        if not self.is_connected:
            raise RuntimeError("Spectrometer not connected")
        
        if not self.laser_on:
            print("⚠️  Warning: Laser is off")
        
        print(f"🔬 Acquiring spectrum (exposure: {ccd_settings.exposure_time}s, accum: {ccd_settings.num_accumulations})")
        
        # Generate dummy Raman spectrum
        wavenumbers, intensities = self._generate_dummy_spectrum()
        
        return wavenumbers, intensities
    
    def _generate_dummy_spectrum(self) -> Tuple[np.ndarray, np.ndarray]:
        """Generate realistic dummy Raman spectrum"""
        # Wavenumber range (typical Raman shift range)
        wavenumbers = np.linspace(200, 3200, 1024)
        
        # Baseline
        baseline = 1000 + 200 * np.random.random(len(wavenumbers))
        
        # Add some Raman peaks
        intensities = baseline.copy()
        
        # Common Raman peaks (example: organic molecules)
        peaks = [
            (520, 800, 30),    # Si peak
            (1000, 500, 40),   # Aromatic ring
            (1350, 300, 50),   # D-band (graphene)
            (1580, 600, 40),   # G-band (graphene)
            (2900, 400, 60),   # C-H stretch
        ]
        
        for center, height, width in peaks:
            intensities += height * np.exp(-((wavenumbers - center) / width) ** 2)
        
        # Add noise
        noise = np.random.normal(0, 50, len(wavenumbers))
        intensities += noise
        
        # Scale by laser power and exposure
        scale_factor = (self.settings.laser_power / 50.0) * 1.0
        intensities *= scale_factor
        
        return wavenumbers, intensities


class DummyRAONSpecSystem:
    """Main RAONSpec system controller"""
    
    def __init__(self):
        self.stage = DummyRAONSpecStage()
        self.ccd = DummyRAONSpecCCD()
        self.spectrometer = DummyRAONSpecSpectrometer()
        self.is_initialized = False
        
    def initialize(self) -> bool:
        """Initialize entire system"""
        print("🚀 Initializing RAONSpec system...")
        self.stage.connect()
        self.ccd.connect()
        self.spectrometer.connect()
        self.is_initialized = True
        print("✅ RAONSpec system ready")
        return True
    
    def shutdown(self) -> bool:
        """Shutdown system"""
        print("🔌 Shutting down RAONSpec system...")
        self.stage.disconnect()
        self.ccd.disconnect()
        self.spectrometer.disconnect()
        self.is_initialized = False
        return True
    
    def acquire_at_position(self, x: float, y: float, z: float,
                           ccd_settings: CCDSettings) -> Dict:
        """Move to position and acquire spectrum"""
        self.stage.move_absolute(x, y, z)
        wavenumbers, intensities = self.spectrometer.acquire_spectrum(ccd_settings)
        
        return {
            "position": {"x": x, "y": y, "z": z},
            "wavenumbers": wavenumbers.tolist(),
            "intensities": intensities.tolist(),
            "settings": {
                "exposure": ccd_settings.exposure_time,
                "accumulations": ccd_settings.num_accumulations,
                "laser_power": self.spectrometer.settings.laser_power
            }
        }
    
    def run_mapping(self, x_start: float, y_start: float, z: float,
                   x_size: float, y_size: float, 
                   step_size: float,
                   ccd_settings: CCDSettings) -> List[Dict]:
        """Run 2D Raman mapping"""
        print(f"🗺️  Starting 2D mapping: {x_size}x{y_size} μm, step={step_size} μm")
        
        results = []
        x_points = int(x_size / step_size) + 1
        y_points = int(y_size / step_size) + 1
        
        total_points = x_points * y_points
        print(f"   Total points: {total_points}")
        
        for i in range(x_points):
            for j in range(y_points):
                x = x_start + i * step_size
                y = y_start + j * step_size
                
                result = self.acquire_at_position(x, y, z, ccd_settings)
                results.append(result)
                
                if (i * y_points + j + 1) % 10 == 0:
                    print(f"   Progress: {i * y_points + j + 1}/{total_points}")
        
        print("✅ Mapping complete")
        return results
    
    def get_system_status(self) -> Dict:
        """Get current system status"""
        return {
            "initialized": self.is_initialized,
            "stage": {
                "connected": self.stage.is_connected,
                "position": {
                    "x": self.stage.current_position.x,
                    "y": self.stage.current_position.y,
                    "z": self.stage.current_position.z
                }
            },
            "ccd": {
                "connected": self.ccd.is_connected,
                "temperature": self.ccd.temperature,
                "stable": self.ccd.is_temperature_stable()
            },
            "spectrometer": {
                "connected": self.spectrometer.is_connected,
                "laser_on": self.spectrometer.laser_on,
                "laser_power": self.spectrometer.settings.laser_power,
                "grating": self.spectrometer.settings.grating.value
            }
        }


# Singleton instance
_raonspec_instance = None

def get_raonspec() -> DummyRAONSpecSystem:
    """Get singleton RAONSpec system instance"""
    global _raonspec_instance
    if _raonspec_instance is None:
        _raonspec_instance = DummyRAONSpecSystem()
        _raonspec_instance.initialize()
    return _raonspec_instance

