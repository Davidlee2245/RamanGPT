"""
Dummy Camera API for Olympus BX Microscope
Simulates camera interface for development
"""

import numpy as np
from typing import Tuple, Optional
import cv2


class DummyOlympusCamera:
    """Simulates Olympus BX research microscope camera"""
    
    def __init__(self):
        self.resolution = (2048, 2048)  # Typical research camera resolution
        self.bit_depth = 16
        self.is_connected = False
        self.exposure_time = 100  # ms
        self.gain = 1.0
        
    def connect(self) -> bool:
        """Connect to camera"""
        print("📷 Connecting to Olympus BX camera...")
        self.is_connected = True
        return True
    
    def disconnect(self) -> bool:
        """Disconnect from camera"""
        print("📷 Disconnecting Olympus BX camera...")
        self.is_connected = False
        return True
    
    def set_exposure(self, exposure_ms: float):
        """Set exposure time in milliseconds"""
        self.exposure_time = exposure_ms
        print(f"📷 Exposure set to {exposure_ms} ms")
    
    def set_gain(self, gain: float):
        """Set camera gain"""
        self.gain = gain
        print(f"📷 Gain set to {gain}")
    
    def capture_image(self) -> np.ndarray:
        """
        Capture a single image
        Returns: numpy array of shape (height, width, 3) for RGB
        """
        if not self.is_connected:
            raise RuntimeError("Camera not connected")
        
        print(f"📷 Capturing image (exposure: {self.exposure_time}ms, gain: {self.gain})")
        
        # Generate dummy image with some features
        image = self._generate_dummy_image()
        return image
    
    def _generate_dummy_image(self) -> np.ndarray:
        """Generate realistic-looking dummy microscopy image"""
        # Create base gray image
        image = np.random.randint(20, 60, (*self.resolution, 3), dtype=np.uint8)
        
        # Add some "cells" or "features"
        num_features = np.random.randint(5, 15)
        for _ in range(num_features):
            center_x = np.random.randint(100, self.resolution[0] - 100)
            center_y = np.random.randint(100, self.resolution[1] - 100)
            radius = np.random.randint(20, 80)
            intensity = np.random.randint(150, 255)
            
            # Draw circular feature
            cv2.circle(image, (center_y, center_x), radius, 
                      (intensity, intensity, intensity), -1)
            
            # Add some bright hotspots (simulating SERS hotspots)
            if np.random.random() > 0.5:
                hotspot_x = center_x + np.random.randint(-radius//2, radius//2)
                hotspot_y = center_y + np.random.randint(-radius//2, radius//2)
                hotspot_radius = np.random.randint(3, 10)
                cv2.circle(image, (hotspot_y, hotspot_x), hotspot_radius,
                          (255, 200, 50), -1)
        
        # Add Gaussian blur to simulate optical blur
        image = cv2.GaussianBlur(image, (5, 5), 1)
        
        # Add noise
        noise = np.random.normal(0, 10, image.shape).astype(np.uint8)
        image = cv2.add(image, noise)
        
        return image
    
    def get_image_info(self) -> dict:
        """Get current camera settings and info"""
        return {
            "resolution": self.resolution,
            "bit_depth": self.bit_depth,
            "exposure_ms": self.exposure_time,
            "gain": self.gain,
            "connected": self.is_connected
        }


# Singleton instance
_camera_instance = None

def get_camera() -> DummyOlympusCamera:
    """Get singleton camera instance"""
    global _camera_instance
    if _camera_instance is None:
        _camera_instance = DummyOlympusCamera()
    return _camera_instance

